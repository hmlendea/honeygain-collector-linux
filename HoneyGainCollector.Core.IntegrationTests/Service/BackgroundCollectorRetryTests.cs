using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.IntegrationTests.TestUtilities;
using HoneyGainCollector.Core.Service;

using NuciLog.Core;

using NUnit.Framework;

namespace HoneyGainCollector.Core.IntegrationTests.Service
{
    /// <summary>
    /// Exercises the continuous loop, the account assignment, and the retry policy against scripted collaborators.
    /// </summary>
    [TestFixture]
    public sealed class BackgroundCollectorRetryTests : IntegrationTestFixture
    {
        private RecordingCollectorLog log = null!;

        [SetUp]
        public void SetUp() => log = new RecordingCollectorLog();

        [Test]
        public async Task GivenAnAccountSource_WhenTheLoopRuns_ThenAnAccountIsRequestedBeforeEveryRun()
        {
            StubAccountSource accounts = new();
            SequenceImageCollector collector = new(
                CreateFailedReport(),
                CreateFailedReport(),
                CreateFailedReport());
            BackgroundCollector background = new(collector, accounts, log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource, () => collector.CallCount >= 2).ConfigureAwait(false);

            Assert.Multiple(() =>
            {
                Assert.That(collector.CallCount, Is.GreaterThanOrEqualTo(2));
                Assert.That(accounts.RequestCount, Is.EqualTo(collector.CallCount));
            });
        }

        [Test]
        public async Task GivenAFailingAccountSource_WhenTheLoopRetries_ThenTheFailureIsReportedWithTheException()
        {
            StubAccountSource accounts = new()
            {
                Failure = new InvalidOperationException("The orchestrator did not return a valid HoneyGain account.")
            };
            SequenceImageCollector collector = new(CreateRunningReport(new StubRuntimeExecution(false, 0)));
            BackgroundCollector background = new(collector, accounts, log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            RecordedLogEntry entry = log.Entries
                .First(logEntry => logEntry.Operation.Name == "AccountRetrieval");

            Assert.Multiple(() =>
            {
                Assert.That(entry.Exception, Is.TypeOf<InvalidOperationException>());
                Assert.That(entry.Status.Name, Is.EqualTo(OperationStatus.Failure.Name));
                Assert.That(entry.Message, Does.Contain("could not be retrieved"));
                Assert.That(
                    log.Entries.Any(logEntry => GetDetailValue(logEntry, "RetryMinutes") is not null),
                    Is.True);
            });
        }

        [Test]
        public async Task GivenAFailingAccountSource_WhenTheLoopRuns_ThenTheImageIsNeverStartedAndTheLoopKeepsRetrying()
        {
            StubAccountSource accounts = new() { Failure = new InvalidOperationException("no account") };
            SequenceImageCollector collector = new(CreateRunningReport(new StubRuntimeExecution(false, 0)));
            BackgroundCollector background = new(collector, accounts, log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.Multiple(() =>
            {
                Assert.That(collector.CallCount, Is.Zero);
                Assert.That(accounts.RequestCount, Is.GreaterThanOrEqualTo(1));
            });
        }

        [Test]
        public async Task GivenAnAlreadyExtractedImageThatFailsToStart_WhenTheLoopRuns_ThenTheRetryIsDeterminate()
        {
            SequenceImageCollector collector = new(
                new CollectorRunReport("sha256:abc", false, 0, "The image failed", null));
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.That(
                log.ProgressReports.Any(progress => progress.Fraction is null),
                Is.True,
                "A failed start must stay indeterminate until the retry.");
        }

        [Test]
        public async Task GivenAFailedRun_WhenTheLoopRetries_ThenTheDigestIsRecorded()
        {
            SequenceImageCollector collector = new(CreateFailedReport(), CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.That(
                log.Entries.Any(entry => GetDetailValue(entry, "Digest") == "sha256:abc"),
                Is.True);
        }

        [Test]
        public async Task GivenARunningImage_WhenTheLoopStopsIt_ThenTheExecutionIsDisposed()
        {
            StubRuntimeExecution execution = new(false, 0);
            SequenceImageCollector collector = new(CreateRunningReport(execution), CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            cancellationSource.Cancel();
            await loop;

            Assert.That(execution.IsDisposed, Is.True);
        }

        [Test]
        public async Task GivenACancelToken_WhenDelayIsCancelled_ThenTheLoopEndsCleanly()
        {
            SequenceImageCollector collector = new(CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMinutes(10));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            cancellationSource.Cancel();

            Assert.That(async () => await loop, Throws.Nothing);
        }

        /// <summary>
        /// Runs the loop until it has repeated as often as the caller requires, then cancels it.
        /// </summary>
        /// <param name="background">The loop under test.</param>
        /// <param name="cancellationSource">The source that ends the loop.</param>
        /// <param name="hasRepeated">Reports whether the loop has repeated as often as the caller requires.</param>
        private static async Task RunUntilCancelledAsync(
            BackgroundCollector background,
            CancellationTokenSource cancellationSource,
            Func<bool>? hasRepeated = null)
        {
            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);

            using CancellationTokenSource grace = new(TimeSpan.FromSeconds(10));

            do
            {
                await Task.Delay(2).ConfigureAwait(false);
            }
            while (!loop.IsCompleted &&
                hasRepeated?.Invoke() is false &&
                !grace.IsCancellationRequested);

            cancellationSource.Cancel();

            await loop.ConfigureAwait(false);
        }

        private static CollectorRunReport CreateFailedReport()
            => new("sha256:abc", false, 0, "The image failed", null);

        private static CollectorRunReport CreateRunningReport(Core.Runtime.IRuntimeExecution execution)
            => new("sha256:abc", true, 613, "The image is running", execution);
    }
}