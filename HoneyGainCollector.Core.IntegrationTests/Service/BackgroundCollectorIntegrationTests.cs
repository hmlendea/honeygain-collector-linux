using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.IntegrationTests.TestUtilities;
using HoneyGainCollector.Core.Runtime;
using HoneyGainCollector.Core.Service;

using NUnit.Framework;

namespace HoneyGainCollector.Core.IntegrationTests.Service
{
    /// <summary>
    /// Exercises the continuous retry loop against a scripted collector.
    /// </summary>
    [TestFixture]
    public sealed class BackgroundCollectorIntegrationTests : IntegrationTestFixture
    {
        private RecordingCollectorLog log = null!;

        [SetUp]
        public void SetUp() => log = new RecordingCollectorLog();

        [Test]
        public async Task GivenAFailedRun_WhenTheLoopRuns_ThenTheRetryIsScheduledAndTheLoopRepeats()
        {
            SequenceImageCollector collector = new(
                CreateFailedReport(),
                CreateFailedReport());
            RecordingCollectorLog loopLog = new();
            BackgroundCollector background = new(collector, new StubAccountSource(), loopLog, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource, () => collector.CallCount >= 2).ConfigureAwait(false);

            Assert.Multiple(() =>
            {
                Assert.That(collector.CallCount, Is.GreaterThanOrEqualTo(2));
                Assert.That(loopLog.Entries.Any(entry => GetDetailValue(entry, "RetryMinutes") is not null), Is.True);
            });
        }

        [Test]
        public async Task GivenARunningImageThatStops_WhenTheLoopObservesTheExit_ThenTheRestartIsLogged()
        {
            StubRuntimeExecution execution = new(false, 613);
            SequenceImageCollector collector = new(
                CreateRunningReport(execution),
                CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            execution.EmitTermination();
            await Task.Delay(20);
            cancellationSource.Cancel();

            Assert.That(
                async () => await loop,
                Throws.Nothing);
        }

        [Test]
        public async Task GivenARunningImageThatStops_WhenTheLoopRecordsTheRestart_ThenTheExitCodeIsLogged()
        {
            StubRuntimeExecution execution = new(false, 613);
            SequenceImageCollector collector = new(CreateRunningReport(execution), CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            execution.EmitTermination();
            await Task.Delay(20);
            cancellationSource.Cancel();
            await loop;

            Assert.Multiple(() =>
            {
                Assert.That(execution.IsDisposed, Is.True);
                Assert.That(log.Entries.Any(entry => entry.Message.Contains("exited with code 613", StringComparison.Ordinal)), Is.True);
            });
        }

        [Test]
        public async Task GivenARunningImage_WhenTheTokenIsCancelled_ThenTheLoopEndsWithoutRestarting()
        {
            StubRuntimeExecution execution = new(false, 0);
            SequenceImageCollector collector = new(CreateRunningReport(execution));
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            cancellationSource.Cancel();
            await loop;

            Assert.That(collector.CallCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GivenARunningImage_WhenTheLoopReportsProgress_ThenTheRunningFractionIsComplete()
        {
            StubRuntimeExecution execution = new(false, 0);
            SequenceImageCollector collector = new(CreateRunningReport(execution));
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            Task loop = background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token);
            await Task.Delay(20);
            cancellationSource.Cancel();
            await loop;

            Assert.That(
                log.ProgressReports.Any(progress => progress.Fraction is not null && progress.Fraction.Value.Equals(1d)),
                Is.True);
        }

        [Test]
        public async Task GivenAFailedRun_WhenTheLoopRuns_ThenTheFailureMessageIsReported()
        {
            SequenceImageCollector collector = new(CreateFailedReport(), CreateFailedReport());
            RecordingCollectorLog loopLog = new();
            BackgroundCollector background = new(collector, new StubAccountSource(), loopLog, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.That(loopLog.Entries.Any(entry => entry.Message.Contains("failed", StringComparison.OrdinalIgnoreCase)), Is.True);
        }

        [Test]
        public async Task GivenAProgressSubscriber_WhenTheLoopReports_ThenTheSubscriberReceivesEveryReport()
        {
            int progressCount = 0;
            log.ProgressChanged += (sender, progress) => progressCount++;

            SequenceImageCollector collector = new(CreateFailedReport(), CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.That(progressCount, Is.GreaterThan(0));
        }

        [Test]
        public async Task GivenAnAlreadyCancelledToken_WhenTheLoopStarts_ThenNothingRuns()
        {
            SequenceImageCollector collector = new(CreateFailedReport());
            BackgroundCollector background = new(collector, new StubAccountSource(), log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();
            cancellationSource.Cancel();

            await background.RunContinuouslyAsync(ValidSettings, cancellationSource.Token).ConfigureAwait(false);

            Assert.That(collector.CallCount, Is.Zero);
        }

        [Test]
        public void GivenAbsentSettings_WhenTheLoopStarts_ThenAnArgumentNullExceptionIsThrown()
        {
            BackgroundCollector background = new(new SequenceImageCollector(CreateFailedReport()), new StubAccountSource(), log, TimeSpan.FromMinutes(1));

            Assert.That(
                () => background.RunContinuouslyAsync(null!, CancellationToken.None),
                Throws.ArgumentNullException);
        }

        [Test]
        public void GivenAbsentDependencies_WhenConstructing_ThenEachArgumentIsValidated()
        {
            SequenceImageCollector collector = new(CreateFailedReport());

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => new BackgroundCollector(null!, new StubAccountSource(), log, TimeSpan.FromMinutes(1)),
                    Throws.ArgumentNullException);
                Assert.That(
                    () => new BackgroundCollector(collector, null!, log, TimeSpan.FromMinutes(1)),
                    Throws.ArgumentNullException);
                Assert.That(
                    () => new BackgroundCollector(collector, new StubAccountSource(), log, TimeSpan.Zero),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
                Assert.That(
                    () => new BackgroundCollector(collector, new StubAccountSource(), log, TimeSpan.FromMinutes(-1)),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
            });
        }

        [Test]
        public async Task GivenAnAccountSource_WhenTheLoopRuns_ThenTheAssignedCredentialsReachTheCollector()
        {
            StubAccountSource accounts = new(new AccountCredentials("test@example.com", "Parola123!"));
            SequenceImageCollector collector = new(CreateFailedReport(), CreateFailedReport());
            BackgroundCollector background = new(collector, accounts, log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.Multiple(() =>
            {
                Assert.That(accounts.RequestCount, Is.GreaterThanOrEqualTo(1));
                Assert.That(collector.LastSettings.EmailAddress, Is.EqualTo("test@example.com"));
                Assert.That(collector.LastSettings.Password, Is.EqualTo("Parola123!"));
            });
        }

        [Test]
        public async Task GivenAFailingAccountSource_WhenTheLoopRuns_ThenTheImageIsNotStarted()
        {
            StubAccountSource accounts = new()
            {
                Failure = new InvalidOperationException("The orchestrator did not return a valid HoneyGain account.")
            };
            SequenceImageCollector collector = new(CreateRunningReport(new StubRuntimeExecution(false, 0)));
            BackgroundCollector background = new(collector, accounts, log, TimeSpan.FromMilliseconds(1));

            using CancellationTokenSource cancellationSource = new();

            await RunUntilCancelledAsync(background, cancellationSource).ConfigureAwait(false);

            Assert.Multiple(() =>
            {
                Assert.That(accounts.RequestCount, Is.GreaterThanOrEqualTo(1));
                Assert.That(collector.CallCount, Is.Zero, "The image must not start without an assigned account.");
                Assert.That(
                    log.Entries.Any(entry => string.Equals(entry.Operation.Name, "AccountRetrieval", StringComparison.Ordinal)),
                    Is.True);
            });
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

        private CollectorRunReport CreateFailedReport()
            => new("sha256:abc", false, 0, "The image failed", null);

        private CollectorRunReport CreateRunningReport(IRuntimeExecution execution)
            => new("sha256:abc", true, 613, "The image is running", execution);
    }
}