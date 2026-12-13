using System;
using System.IO;

using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class ImageRuntimePathsTests
    {
        [Test]
        public static void GivenAnExplicitStorageDirectory_WhenPathsAreCreated_ThenAllPathsStayUnderIt()
        {
            string baseDirectory = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(baseDirectory, "state");

            Assert.Multiple(() =>
            {
                Assert.That(paths.ImagesDirectory, Is.EqualTo(Path.Combine(baseDirectory, "state", "images")));
                Assert.That(paths.LogsDirectory, Is.EqualTo(Path.Combine(baseDirectory, "state", "logs")));
                Assert.That(paths.CurrentImagePointerPath, Is.EqualTo(Path.Combine(paths.ImagesDirectory, "current-image")));
            });
        }

        [Test]
        public static void GivenAnEmptyStorageDirectory_WhenPathsAreCreated_ThenTheBaseDirectoryIsUsed()
        {
            string baseDirectory = BuildTemporaryDirectory();
            ImageRuntimePaths paths = new(baseDirectory, string.Empty);

            Assert.That(paths.ImagesDirectory, Is.EqualTo(Path.Combine(baseDirectory, "images")));
        }

        [Test]
        public static void GivenAnImageLabel_WhenItsDirectoryIsCreated_ThenDigestSeparatorsAreRemoved()
            => Assert.That(
                ImageRuntimePaths.CreateImageDirectoryName("linux-amd64", "sha256:abc"),
                Is.EqualTo("linux-amd64-abc"));

        [Test]
        public static void GivenAnImageDirectory_WhenItsRuntimeRootIsResolved_ThenRootfsIsAppended()
        {
            string imageDirectory = Path.Combine(BuildTemporaryDirectory(), "image");

            Assert.That(
                ImageRuntimePaths.GetRuntimeRoot(imageDirectory),
                Is.EqualTo(Path.Combine(imageDirectory, "rootfs")));
        }

        private static string BuildTemporaryDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
