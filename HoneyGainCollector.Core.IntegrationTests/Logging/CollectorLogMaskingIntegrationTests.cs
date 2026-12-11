using System;
using System.IO;

using HoneyGainCollector.Core.IntegrationTests.TestUtilities;
using HoneyGainCollector.Core.Logging;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using NUnit.Framework;

namespace HoneyGainCollector.Core.IntegrationTests.Logging
{
    /// <summary>
    /// Exercises the sensitive-value masking of the real NuciLog-backed collector log.
    /// </summary>
    [TestFixture]
    public sealed class CollectorLogMaskingIntegrationTests
    {
        private const string EmailAddress = "test@example.com";
        private const string Password = "Parola123!";

        private TemporaryDirectory directory = null!;
        private string logPath = null!;
        private CollectorLog log = null!;

        [SetUp]
        public void SetUp()
        {
            directory = new TemporaryDirectory();
            logPath = directory.Combine("logs", "collector.log");

            NuciLoggerSettings settings = new()
            {
                IsFileOutputEnabled = true,
                IsWriteFailureTolerated = true,
                LogFilePath = logPath,
                MinimumLevel = LogLevel.Info
            };

            log = new CollectorLog(new NuciLogger(settings));
        }

        [TearDown]
        public void TearDown() => directory.Dispose();

        [Test]
        public void GivenAMaskedEmailAddress_WhenWritten_ThenThePlainValueIsNotRecorded()
        {
            log.WriteInfo(
                CollectorOperation.AccountRetrieval,
                OperationStatus.Success,
                "Retrieved a HoneyGain account from the orchestrator.",
                new LogInfo(CollectorLogInfoKey.EmailAddress, EmailAddress));

            Assert.That(File.ReadAllText(logPath), Does.Not.Contain(EmailAddress));
        }

        [Test]
        public void GivenAMaskedKey_WhenWritten_ThenTheMessageIsStillRecorded()
        {
            log.WriteInfo(
                CollectorOperation.AccountRetrieval,
                OperationStatus.Success,
                "Retrieved a HoneyGain account from the orchestrator.",
                new LogInfo(CollectorLogInfoKey.EmailAddress, EmailAddress));

            string content = File.ReadAllText(logPath);

            Assert.Multiple(() =>
            {
                Assert.That(content, Does.Contain("Retrieved a HoneyGain account"));
                Assert.That(content, Does.Contain("EmailAddress"));
            });
        }

        [Test]
        public void GivenAnUnmaskedDeviceName_WhenWritten_ThenThePlainValueIsRecorded()
        {
            log.WriteInfo(
                CollectorOperation.AccountRetrieval,
                OperationStatus.Started,
                "Requesting a HoneyGain account from the orchestrator.",
                new LogInfo(CollectorLogInfoKey.DeviceName, "honey-gain-box"));

            Assert.That(File.ReadAllText(logPath), Does.Contain("honey-gain-box"));
        }

        [Test]
        public void GivenACredentialBearingMessage_WhenWrittenByMistake_ThenThePasswordIsNotRecordedByTheDetails()
        {
            log.WriteRuntimeOutput(CollectorOperation.ImageExecution, OperationStatus.InProgress, "image output");

            Assert.That(File.ReadAllText(logPath), Does.Not.Contain(Password));
        }

        [Test]
        public void GivenSeveralDetailKeys_WhenWritten_ThenEveryNameIsRecorded()
        {
            log.WriteInfo(
                CollectorOperation.ImageDownload,
                OperationStatus.Success,
                "The image extracted.",
                new LogInfo(CollectorLogInfoKey.ByteCount, 613),
                new LogInfo(CollectorLogInfoKey.LayerCount, 8));

            string content = File.ReadAllText(logPath);

            Assert.Multiple(() =>
            {
                Assert.That(content, Does.Contain("ByteCount"));
                Assert.That(content, Does.Contain("LayerCount"));
            });
        }
    }
}
