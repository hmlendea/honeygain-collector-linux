using System;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Logging;
using HoneyGain.ImageRuntime.Processes;
using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class ConfigurationAndValueTests
    {
        [Test]
        public static void GivenDefaultSettings_WhenInspected_ThenProductionDefaultsAreAvailable()
        {
            ImageRuntimeSettings settings = new();

            Assert.Multiple(() =>
            {
                Assert.That(ImageRuntimeSettings.SectionName, Is.EqualTo("imageRuntimeSettings"));
                Assert.That(settings.RegistryHost, Is.EqualTo("registry-1.docker.io"));
                Assert.That(settings.RegistryAuthenticationHost, Is.EqualTo("auth.docker.io"));
                Assert.That(settings.RegistryServiceName, Is.EqualTo("registry.docker.io"));
                Assert.That(settings.ImageRepository, Is.EqualTo("honeygain/honeygain"));
                Assert.That(settings.ImageTag, Is.EqualTo("latest"));
                Assert.That(settings.MaximumExtractedBytes, Is.EqualTo(4294967296));
                Assert.That(settings.MaximumArchiveEntries, Is.EqualTo(200000));
                Assert.That(settings.MaximumLogLines, Is.EqualTo(400));
                Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(10));
                Assert.That(settings.IsAutoStartEnabled, Is.False);
                Assert.That(settings.IsGatheringEnabled, Is.False);
            });
        }

        [Test]
        public static void GivenMissingDeviceName_WhenSettingsAreValidated_ThenValidationFails()
        {
            ImageRuntimeSettings settings = new()
            {
                OrchestratorUrl = "https://example.com",
                OrchestratorApiKey = "example-api-key",
            };

            Assert.That(
                () => settings.Validate(),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public static void GivenCompleteSettings_WhenSettingsAreValidated_ThenValidationSucceeds()
        {
            ImageRuntimeSettings settings = new()
            {
                DeviceName = "Angetenar",
                OrchestratorUrl = "https://example.com",
                OrchestratorApiKey = "example-api-key",
            };

            Assert.That(() => settings.Validate(), Throws.Nothing);
        }

        [Test]
        public static void GivenRuntimeConstants_WhenInspected_ThenPublishedNamesAreStable()
        {
            Assert.Multiple(() =>
            {
                Assert.That(ImageRuntimeEnvironmentVariables.Email, Is.EqualTo("EMAIL"));
                Assert.That(ImageRuntimeEnvironmentVariables.Password, Is.EqualTo("PASSWORD"));
                Assert.That(ImageRuntimeEnvironmentVariables.DeviceName, Is.EqualTo("DEVICE_NAME"));
                Assert.That(RuntimeEnvironmentVariables.LibraryPath, Is.EqualTo("LD_LIBRARY_PATH"));
                Assert.That(RuntimePlanBuilder.Entrypoint, Is.EqualTo("app/honeygain"));
            });
        }

        [Test]
        public static void GivenProgressAndOutputValues_WhenCreated_ThenTheirPayloadsArePreserved()
        {
            ImageRuntimeProgress progress = new("Downloading", 0.5);
            ProcessOutputLine output = new("ready");

            Assert.Multiple(() =>
            {
                Assert.That(progress.Message, Is.EqualTo("Downloading"));
                Assert.That(progress.Fraction, Is.EqualTo(0.5));
                Assert.That(output.Text, Is.EqualTo("ready"));
            });
        }
    }
}
