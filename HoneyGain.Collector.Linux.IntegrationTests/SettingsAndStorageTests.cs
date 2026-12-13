using System;
using System.IO;
using System.Linq;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;
using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class SettingsAndStorageTests
    {
        [Test]
        public void GivenValidSettings_WhenValidated_ThenCredentialsAndDefaultsArePreserved()
        {
            ImageRuntimeSettings settings = BuildSettings();

            settings.Validate();

            Assert.Multiple(() =>
            {
                Assert.That(settings.HasCredentials, Is.True);
                Assert.That(settings.DeviceName, Is.EqualTo("Angetenar"));
                Assert.That(settings.ImageRepository, Is.EqualTo("honeygain/honeygain"));
                Assert.That(settings.ImageTag, Is.EqualTo("latest"));
            });
        }

        [TestCase("", false)]
        [TestCase("Angetenar", true)]
        public void GivenSettings_WhenCredentialsAreChecked_ThenTheDeviceNameControlsAvailability(
            string deviceName,
            bool expected)
        {
            ImageRuntimeSettings settings = BuildSettings();
            settings.DeviceName = deviceName;

            Assert.That(settings.HasCredentials, Is.EqualTo(expected));
        }

        [Test]
        public void GivenRuntimePaths_WhenCreated_ThenAllManagedDirectoriesExist()
        {
            string root = CreateTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");

            paths.EnsureCreated();

            Assert.Multiple(() =>
            {
                Assert.That(Directory.Exists(paths.ImagesDirectory), Is.True);
                Assert.That(Directory.Exists(paths.LogsDirectory), Is.True);
                Assert.That(Path.IsPathFullyQualified(paths.CurrentImagePointerPath), Is.True);
                Assert.That(
                    ImageRuntimePaths.GetRuntimeRoot(paths.GetImageDirectory("linux-amd64", "sha256:abc")),
                    Does.Contain("rootfs"));
            });
        }

        [Test]
        public void GivenCompleteAndIncompleteImages_WhenInventoryIsLoaded_ThenEffectiveImagePrefersCompleteImage()
        {
            string root = CreateTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            string complete = paths.GetImageDirectory("linux-amd64", "sha256:complete");
            string incomplete = paths.GetImageDirectory("linux-amd64", "sha256:incomplete");
            Directory.CreateDirectory(ImageRuntimePaths.GetRuntimeRoot(complete));
            Directory.CreateDirectory(ImageRuntimePaths.GetRuntimeRoot(incomplete));
            Directory.CreateDirectory(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(complete), "app"));
            File.WriteAllText(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(complete), "app", "honeygain"), "#!/bin/sh\n");

            LocalImageInventory inventory = new(paths);
            LocalImage? effective = inventory.GetEffectiveImage();

            Assert.That(effective, Is.Not.Null);
            Assert.That(effective?.Digest, Is.EqualTo("sha256:complete"));
        }

        [Test]
        public void GivenMultipleImages_WhenRetainingOne_ThenOtherImagesAreRemoved()
        {
            string root = CreateTemporaryDirectory();
            ImageRuntimePaths paths = new(root, "state");
            paths.EnsureCreated();
            string retained = paths.GetImageDirectory("linux-amd64", "sha256:retained");
            string removed = paths.GetImageDirectory("linux-amd64", "sha256:removed");
            Directory.CreateDirectory(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(retained), "app"));
            Directory.CreateDirectory(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(removed), "app"));
            File.WriteAllText(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(retained), "app", "honeygain"), "#!/bin/sh\n");
            File.WriteAllText(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(removed), "app", "honeygain"), "#!/bin/sh\n");
            LocalImageInventory inventory = new(paths);
            LocalImage target = inventory.GetAll().Single(image => image.Digest == "sha256:retained");

            int removedCount = inventory.RetainOnly(target.Label);

            Assert.Multiple(() =>
            {
                Assert.That(removedCount, Is.EqualTo(1));
                Assert.That(inventory.GetAll().Select(image => image.Digest), Is.EquivalentTo(new[] { "sha256:retained" }));
            });
        }

        private static ImageRuntimeSettings BuildSettings()
            => new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
                OrchestratorApiKey = "example-api-key",
                OrchestratorUrl = "https://example.com",
                ImageRepository = "honeygain/honeygain",
                ImageTag = "latest",
                MaximumArchiveEntries = 8,
                MaximumExtractedBytes = 1024,
            };

        private static string CreateTemporaryDirectory()
        {
            string path = Path.Combine(Path.GetTempPath(), "honeygain-integration", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }
}
