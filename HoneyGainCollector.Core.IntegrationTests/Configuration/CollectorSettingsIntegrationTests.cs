using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.IntegrationTests.TestUtilities;
using HoneyGainCollector.Core.Registry;
using HoneyGainCollector.Core.Service;
using HoneyGainCollector.Core.Storage;

using NUnit.Framework;

namespace HoneyGainCollector.Core.IntegrationTests.Configuration
{
    /// <summary>
    /// Exercises the settings validation boundary through the real collector entry point.
    /// </summary>
    [TestFixture]
    public sealed class CollectorSettingsIntegrationTests : IntegrationTestFixture
    {
        private TemporaryDirectory directory = null!;
        private ImageCollector collector = null!;

        [SetUp]
        public void SetUp()
        {
            directory = new TemporaryDirectory();
            collector = new ImageCollector(
                new StubRegistryClient(
                    "token",
                    CreateManifest(
                        "sha256:abc",
                        "{\"schemaVersion\":2,\"layers\":[{\"mediaType\":\"application/vnd.oci.image.layer.v1.tar+gzip\",\"digest\":\"sha256:layer\",\"size\":1}]}"),
                    [1]),
                new StubImageExtractor("app/honeygain", 1, null),
                new StubRuntimeExecutor(false, 0, null),
                new RecordingCollectorLog(),
                new CollectorPaths(directory.Path),
                ArmPlatform,
                TimeSpan.FromMilliseconds(1));
        }

        [TearDown]
        public void TearDown() => directory.Dispose();

        [Test]
        public void GivenCompleteCredentials_WhenValidating_ThenNoExceptionIsThrown()
            => Assert.That(() => ValidSettings.Validate(), Throws.Nothing);

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankDeviceName_WhenValidating_ThenAnArgumentExceptionIsThrown(string deviceName)
            => Validate(settings => settings.DeviceName = deviceName, nameof(CollectorSettings.DeviceName));

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("http://test.url.com")]
        public void GivenAnInvalidOrchestratorUrl_WhenValidating_ThenAnArgumentExceptionIsThrown(string orchestratorUrl)
            => Validate(settings => settings.OrchestratorUrl = orchestratorUrl, nameof(CollectorSettings.OrchestratorUrl));

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankOrchestratorApiKey_WhenValidating_ThenAnArgumentExceptionIsThrown(string orchestratorApiKey)
            => Validate(settings => settings.OrchestratorApiKey = orchestratorApiKey, nameof(CollectorSettings.OrchestratorApiKey));

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankRegistryHost_WhenValidating_ThenAnArgumentExceptionIsThrown(string registryHost)
            => Validate(settings => settings.RegistryHost = registryHost, nameof(CollectorSettings.RegistryHost));

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankRepository_WhenValidating_ThenAnArgumentExceptionIsThrown(string repository)
            => Validate(settings => settings.ImageRepository = repository, nameof(CollectorSettings.ImageRepository));

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankTag_WhenValidating_ThenAnArgumentExceptionIsThrown(string tag)
            => Validate(settings => settings.ImageTag = tag, nameof(CollectorSettings.ImageTag));

        [TestCase(0)]
        [TestCase(-1)]
        public void GivenAMaximumExtractedBytesThatIsNotPositive_WhenValidating_ThenAnArgumentOutOfRangeExceptionIsThrown(long maximumExtractedBytes)
            => ValidateOutOfRange(settings => settings.MaximumExtractedBytes = maximumExtractedBytes, nameof(CollectorSettings.MaximumExtractedBytes));

        [TestCase(0)]
        [TestCase(-1)]
        public void GivenAMaximumArchiveEntriesThatIsNotPositive_WhenValidating_ThenAnArgumentOutOfRangeExceptionIsThrown(int maximumArchiveEntries)
            => ValidateOutOfRange(settings => settings.MaximumArchiveEntries = maximumArchiveEntries, nameof(CollectorSettings.MaximumArchiveEntries));

        [TestCase(0)]
        [TestCase(-1)]
        public void GivenARetryIntervalThatIsNotPositive_WhenValidating_ThenAnArgumentOutOfRangeExceptionIsThrown(int retryIntervalMinutes)
            => ValidateOutOfRange(settings => settings.RetryIntervalMinutes = retryIntervalMinutes, nameof(CollectorSettings.RetryIntervalMinutes));

        [Test]
        public void GivenCompleteCredentials_WhenCheckingHasCredentials_ThenTrueIsReturned()
            => Assert.That(ValidSettings.HasCredentials, Is.True);

        [TestCase("")]
        [TestCase("   ")]
        public async Task GivenABlankDeviceName_WhenRunning_ThenTheValidationErrorStopsTheRun(string deviceName)
        {
            CollectorSettings settings = ValidSettings;
            settings.DeviceName = deviceName;

            Assert.That(
                async () => await collector.RunAsync(settings, CancellationToken.None),
                Throws.ArgumentException);
        }

        [Test]
        public void GivenTheShippedSettings_WhenBoundingTheConfiguration_ThenThePlaceholdersAndDefaultsAreLoaded()
        {
            ConfigurationBuilder builder = new();
            builder.SetBasePath(TestContext.CurrentContext.TestDirectory);
            builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
            IConfiguration configuration = builder.Build();

            CollectorSettings settings = new();
            configuration.GetSection(CollectorSettings.SectionName).Bind(settings);

            Assert.Multiple(() =>
            {
                Assert.That(settings.DeviceName, Is.EqualTo("my-linux-host"));
                Assert.That(settings.OrchestratorUrl, Is.EqualTo("[[HONEYGAIN_GATHERERS_ORCHESTRATOR_BASE_URL]]"));
                Assert.That(settings.OrchestratorApiKey, Is.EqualTo("[[HONEYGAIN_GATHERERS_ORCHESTRATOR_API_KEY]]"));
                Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(10));
                Assert.That(settings.RegistryHost, Is.EqualTo("registry-1.docker.io"));
                Assert.That(settings.ImageRepository, Is.EqualTo("honeygain/honeygain"));
                Assert.That(settings.ImageTag, Is.EqualTo("latest"));
                Assert.That(settings.StorageDirectory, Is.Empty);
            });
        }

        private static void Validate(Action<CollectorSettings> change, string expectedParameterName)
        {
            CollectorSettings settings = ValidSettings;
            change(settings);

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate())!;

            Assert.That(exception.ParamName, Is.EqualTo(expectedParameterName));
        }

        private static void ValidateOutOfRange(Action<CollectorSettings> change, string expectedParameterName)
        {
            CollectorSettings settings = ValidSettings;
            change(settings);

            ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => settings.Validate())!;

            Assert.That(exception.ParamName, Is.EqualTo(expectedParameterName));
        }
    }
}