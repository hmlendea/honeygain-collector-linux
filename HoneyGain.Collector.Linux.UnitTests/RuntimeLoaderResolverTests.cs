using System;
using System.IO;
using System.Linq;

using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class RuntimeLoaderResolverTests
    {
        [Test]
        public static void GivenAnEmptyRuntimeRoot_WhenLibrariesAreResolved_ThenNoDirectoriesAreReturned()
        {
            string root = BuildTemporaryDirectory();

            Assert.Multiple(() =>
            {
                Assert.That(RuntimeLoaderResolver.FindLoader(root), Is.Null);
                Assert.That(RuntimeLoaderResolver.GetLibraryDirectories(root), Is.Empty);
            });
        }

        [Test]
        public static void GivenAStandardLoaderAndLibraryDirectories_WhenResolved_ThenExistingPathsAreReturned()
        {
            string root = BuildTemporaryDirectory();
            string loader = Path.Combine(root, "lib", "ld-linux-x86-64.so.2");
            string firstLibrary = Path.Combine(root, "lib");
            string secondLibrary = Path.Combine(root, "usr", "lib");
            Directory.CreateDirectory(firstLibrary);
            Directory.CreateDirectory(secondLibrary);
            File.WriteAllText(loader, "loader");

            string[] libraries = RuntimeLoaderResolver.GetLibraryDirectories(root).ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(RuntimeLoaderResolver.FindLoader(root), Is.EqualTo(loader));
                Assert.That(libraries, Does.Contain(firstLibrary));
                Assert.That(libraries, Does.Contain(secondLibrary));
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
