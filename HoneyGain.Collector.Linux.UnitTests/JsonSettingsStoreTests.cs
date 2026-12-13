using System;
using System.IO;

using HoneyGain.ImageRuntime.Configuration;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class JsonSettingsStoreTests
    {
        [Test]
        public static void GivenNoPersistedFile_WhenSettingsAreLoaded_ThenDefaultsAreReturned()
        {
            string directory = BuildTemporaryDirectory();
            ImageRuntimeSettings defaults = BuildSettings();
            JsonSettingsStore store = new(directory, defaults);

            ImageRuntimeSettings loaded = store.Load();

            Assert.Multiple(() =>
            {
                Assert.That(loaded.DeviceName, Is.EqualTo("Angetenar"));
                Assert.That(loaded.RetryIntervalMinutes, Is.EqualTo(defaults.RetryIntervalMinutes));
                Assert.That(File.Exists(store.FilePath), Is.False);
            });
        }

        [Test]
        public static void GivenSettings_WhenTheyAreSavedAndLoaded_ThenValuesRoundTrip()
        {
            string directory = BuildTemporaryDirectory();
            JsonSettingsStore store = new(directory, BuildSettings());
            ImageRuntimeSettings settings = BuildSettings();
            settings.DeviceName = "DummyUser";
            settings.RetryIntervalMinutes = 16;
            settings.StorageDirectory = "state";

            store.Save(settings);
            ImageRuntimeSettings loaded = store.Load();

            Assert.Multiple(() =>
            {
                Assert.That(File.Exists(store.FilePath), Is.True);
                Assert.That(loaded.DeviceName, Is.EqualTo("DummyUser"));
                Assert.That(loaded.RetryIntervalMinutes, Is.EqualTo(16));
                Assert.That(loaded.StorageDirectory, Is.EqualTo("state"));
            });
        }

        [Test]
        public static void GivenMalformedPersistedJson_WhenSettingsAreLoaded_ThenTheInvalidFileIsRejected()
        {
            string directory = BuildTemporaryDirectory();
            JsonSettingsStore store = new(directory, BuildSettings());
            File.WriteAllText(store.FilePath, "{ invalid");

            ImageRuntimeSettings loaded = store.Load();

            Assert.That(loaded.DeviceName, Is.EqualTo("Angetenar"));
        }

        private static ImageRuntimeSettings BuildSettings()
            => new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
                OrchestratorApiKey = "example-api-key",
                OrchestratorUrl = "https://example.com",
                RetryIntervalMinutes = 4,
            };

        private static string BuildTemporaryDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
