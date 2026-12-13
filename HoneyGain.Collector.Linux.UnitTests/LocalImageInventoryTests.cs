using System;
using System.IO;
using System.Linq;

using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class LocalImageInventoryTests
    {
        [TestCase("linux-amd64-abc", "sha256:abc")]
        [TestCase("linux-arm64-sha256:def", "sha256:sha256:def")]
        [TestCase("plain", "plain")]
        [TestCase("trailing-", "trailing-")]
        public static void GivenAnImageLabel_WhenItsDigestIsDerived_ThenTheDigestIsNormalised(
            string label,
            string expectedDigest)
            => Assert.That(LocalImageInventory.DeriveDigest(label), Is.EqualTo(expectedDigest));

        [Test]
        public static void GivenNoImageDirectory_WhenInventoryIsLoaded_ThenItIsEmpty()
        {
            ImageRuntimePaths paths = new(BuildTemporaryDirectory(), "state");
            LocalImageInventory inventory = new(paths);

            Assert.Multiple(() =>
            {
                Assert.That(inventory.GetAll(), Is.Empty);
                Assert.That(inventory.GetEffectiveImage(), Is.Null);
            });
        }

        [Test]
        public static void GivenOnlyIncompleteImages_WhenEffectiveImageIsResolved_ThenTheLastOrderedImageIsReturned()
        {
            string baseDirectory = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(baseDirectory, "state");
            paths.EnsureCreated();
            Directory.CreateDirectory(paths.GetImageDirectory("linux-amd64", "sha256:aaa"));
            Directory.CreateDirectory(paths.GetImageDirectory("linux-amd64", "sha256:zzz"));
            LocalImageInventory inventory = new(paths);

            LocalImage? image = inventory.GetEffectiveImage();

            Assert.That(image?.Digest, Is.EqualTo("sha256:zzz"));
        }

        [Test]
        public static void GivenAnActiveOlderImage_WhenEffectiveImageIsResolved_ThenThePointerWins()
        {
            string baseDirectory = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(baseDirectory, "state");
            paths.EnsureCreated();
            string older = paths.GetImageDirectory("linux-amd64", "sha256:old");
            string newer = paths.GetImageDirectory("linux-amd64", "sha256:new");
            Directory.CreateDirectory(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(older), "app"));
            Directory.CreateDirectory(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(newer), "app"));
            File.WriteAllText(Path.Combine(ImageRuntimePaths.GetRuntimeRoot(newer), "app", "honeygain"), "runtime");
            File.WriteAllText(paths.CurrentImagePointerPath, older);
            LocalImageInventory inventory = new(paths);

            LocalImage? image = inventory.GetEffectiveImage();

            Assert.That(image?.Digest, Is.EqualTo("sha256:old"));
        }

        [Test]
        public static void GivenTwoImages_WhenOneIsRemoved_ThenOnlyTheOtherRemains()
        {
            string baseDirectory = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(baseDirectory, "state");
            paths.EnsureCreated();
            string retained = paths.GetImageDirectory("linux-amd64", "sha256:retained");
            string removed = paths.GetImageDirectory("linux-amd64", "sha256:removed");
            Directory.CreateDirectory(retained);
            Directory.CreateDirectory(removed);
            LocalImageInventory inventory = new(paths);

            bool wasRemoved = inventory.Remove(Path.GetFileName(removed));

            Assert.Multiple(() =>
            {
                Assert.That(wasRemoved, Is.True);
                Assert.That(Directory.Exists(removed), Is.False);
                Assert.That(inventory.GetAll().Select(image => image.Label), Is.EqualTo(new[] { Path.GetFileName(retained) }));
            });
        }

        private static string BuildTemporaryDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
