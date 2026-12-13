using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Logging;
using HoneyGain.ImageRuntime.Runtime;
using HoneyGain.ImageRuntime.Service;
using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class RuntimeIntegrationTests
    {
        [Test]
        public async Task GivenARegistryAndExtractor_WhenAnImageRuns_ThenItIsExtractedAndStarted()
        {
            string root = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            FakeRegistryClient registry = new();
            FakeImageExtractor extractor = new();
            FakeRuntimeExecution execution = new();
            FakeRuntimeExecutor executor = new(execution);
            ImageRuntimeSettings settings = BuildSettings();
            ImageRunner runner = new(
                registry,
                extractor,
                executor,
                new FakeImageRuntimeLog(),
                paths,
                RuntimePlatform.FromArchitecture("amd64"),
                TimeSpan.Zero);

            ImageRunReport report = await runner.RunAsync(settings, CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(report.IsUpdate, Is.True);
                Assert.That(report.ExtractedBytes, Is.EqualTo(42));
                Assert.That(report.Execution, Is.SameAs(execution));
                Assert.That(registry.OpenLayerCalls, Is.EqualTo(1));
                Assert.That(extractor.Calls, Is.EqualTo(1));
                Assert.That(executor.Calls, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task GivenTheSameImage_WhenItRunsTwice_ThenTheSecondRunReusesTheLocalImage()
        {
            string root = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            FakeRegistryClient registry = new();
            FakeImageExtractor extractor = new();
            FakeRuntimeExecutor executor = new(new FakeRuntimeExecution());
            ImageRunner runner = new(
                registry,
                extractor,
                executor,
                new FakeImageRuntimeLog(),
                paths,
                RuntimePlatform.FromArchitecture("amd64"),
                TimeSpan.Zero);
            ImageRuntimeSettings settings = BuildSettings();

            ImageRunReport first = await runner.RunAsync(settings, CancellationToken.None);
            ImageRunReport second = await runner.RunAsync(settings, CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(first.IsUpdate, Is.True);
                Assert.That(second.IsUpdate, Is.False);
                Assert.That(second.ExtractedBytes, Is.Zero);
                Assert.That(registry.OpenLayerCalls, Is.EqualTo(1));
                Assert.That(extractor.Calls, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task GivenAnExtractionFailure_WhenAnImageRuns_ThenTheFailureIsPropagatedAndNoExecutionStarts()
        {
            string root = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            FakeImageExtractor extractor = new(new InvalidOperationException("layer expansion limit"));
            FakeRuntimeExecutor executor = new(new FakeRuntimeExecution());
            ImageRunner runner = new(
                new FakeRegistryClient(),
                extractor,
                executor,
                new FakeImageRuntimeLog(),
                paths,
                RuntimePlatform.FromArchitecture("amd64"),
                TimeSpan.Zero);

            Assert.That(
                async () => await runner.RunAsync(BuildSettings(), CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
            Assert.That(executor.Calls, Is.Zero);
        }

        [Test]
        public async Task GivenAnImmediateProcessExit_WhenAnImageRuns_ThenTheReportDoesNotExposeAnExecution()
        {
            string root = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            FakeRuntimeExecution execution = new(true, 3);
            ImageRunner runner = new(
                new FakeRegistryClient(),
                new FakeImageExtractor(),
                new FakeRuntimeExecutor(execution),
                new FakeImageRuntimeLog(),
                paths,
                RuntimePlatform.FromArchitecture("amd64"),
                TimeSpan.Zero);

            ImageRunReport report = await runner.RunAsync(BuildSettings(), CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(report.Execution, Is.Null);
                Assert.That(report.Message, Does.Contain("code 3"));
            });
        }

        [Test]
        public async Task GivenCancellation_WhenTheBackgroundRunnerIsRunning_ThenItStopsCleanly()
        {
            FakeImageRunner runner = new();
            FakeAccountSource accountSource = new();
            using CancellationTokenSource cancellation = new();
            Task run = new BackgroundImageRunner(
                runner,
                accountSource,
                new FakeImageRuntimeLog(),
                TimeSpan.FromHours(1))
                .RunContinuouslyAsync(BuildSettings(), cancellation.Token);

            await Task.Delay(50);
            cancellation.Cancel();
            await run;

            Assert.Multiple(() =>
            {
                Assert.That(runner.Calls, Is.EqualTo(1));
                Assert.That(accountSource.Calls, Is.EqualTo(1));
            });
        }

        private static ImageRuntimeSettings BuildSettings()
            => new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                ImageRepository = "honeygain/honeygain",
                ImageTag = "latest",
                MaximumArchiveEntries = 8,
                MaximumExtractedBytes = 1024,
                OrchestratorApiKey = "example-api-key",
                OrchestratorUrl = "https://example.com",
                Password = "example-password",
            };

        private static string BuildTemporaryDirectory()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "honeygain-integration",
                Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }
}
