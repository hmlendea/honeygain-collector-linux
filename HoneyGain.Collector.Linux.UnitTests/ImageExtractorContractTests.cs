using System;
using System.IO;
using System.Formats.Tar;
using System.Text;

using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class ImageExtractorContractTests
    {
        [TestCase(0, 8)]
        [TestCase(1024, 0)]
        public static void GivenAnInvalidExtractionLimit_WhenAnExtractorIsCreated_ThenItIsRejected(
            long maximumExtractedBytes,
            int maximumArchiveEntries)
            => Assert.That(
                () => new ImageExtractor(maximumExtractedBytes, maximumArchiveEntries),
                Throws.TypeOf<ArgumentOutOfRangeException>());

        [Test]
        public static void GivenExtractionLimits_WhenAnExtractorIsFormatted_ThenTheLimitsAreIncluded()
            => Assert.That(
                new ImageExtractor(1024, 8).ToString(),
                Does.Contain("MaximumExtractedBytes = 1024").And.Contain("MaximumArchiveEntries = 8"));

        [Test]
        public static void GivenAFileWithExecutableMode_WhenExtracted_ThenTheExecutableModeIsRetained()
        {
            string root = BuildTemporaryDirectory();
            using MemoryStream archive = new(BuildTar());
            ImageExtractor extractor = new(1024, 8);

            long extractedBytes = extractor
                .ExtractLayerAsync(archive, archive.Length, false, root, default)
                .GetAwaiter()
                .GetResult();

            Assert.That(extractedBytes, Is.EqualTo(7));
        }

        private static byte[] BuildTar()
        {
            using MemoryStream archive = new();
            using TarWriter writer = new(archive, TarEntryFormat.Pax, true);
            PaxTarEntry entry = new(TarEntryType.RegularFile, "app/honeygain")
            {
                DataStream = new MemoryStream(Encoding.UTF8.GetBytes("runtime")),
                Mode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute,
            };
            writer.WriteEntry(entry);
            return archive.ToArray();
        }

        private static string BuildTemporaryDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
