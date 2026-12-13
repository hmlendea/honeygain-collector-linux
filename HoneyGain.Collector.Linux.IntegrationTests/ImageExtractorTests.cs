using System;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Storage;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class ImageExtractorTests
    {
        [Test]
        public async Task GivenAPlainTarLayer_WhenExtracted_ThenFilesAreWrittenToTheRuntimeRoot()
        {
            string root = BuildTemporaryDirectory();
            byte[] layer = BuildTar(("app/honeygain", "runtime", TarEntryType.RegularFile));
            ImageExtractor extractor = new(1024, 8);

            long extractedBytes = await extractor.ExtractLayerAsync(
                new MemoryStream(layer),
                layer.Length,
                false,
                root,
                CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(extractedBytes, Is.EqualTo(7));
                Assert.That(File.ReadAllText(Path.Combine(root, "app", "honeygain")), Is.EqualTo("runtime"));
            });
        }

        [Test]
        public async Task GivenAGzipTarLayer_WhenExtracted_ThenTheCompressedLayerIsExpanded()
        {
            string root = BuildTemporaryDirectory();
            byte[] tar = BuildTar(("app/honeygain", "runtime", TarEntryType.RegularFile));
            using MemoryStream compressed = new();
            using (GZipStream gzip = new(compressed, CompressionLevel.Optimal, true))
            {
                await gzip.WriteAsync(tar);
            }

            ImageExtractor extractor = new(1024, 8);
            await extractor.ExtractLayerAsync(
                new MemoryStream(compressed.ToArray()),
                compressed.Length,
                true,
                root,
                CancellationToken.None);

            Assert.That(File.Exists(Path.Combine(root, "app", "honeygain")), Is.True);
        }

        [Test]
        public void GivenAPathTraversalEntry_WhenExtracted_ThenTheLayerIsRejected()
        {
            string root = BuildTemporaryDirectory();
            byte[] layer = BuildTar(("../escape", "blocked", TarEntryType.RegularFile));
            ImageExtractor extractor = new(1024, 8);

            Assert.That(
                async () => await extractor.ExtractLayerAsync(
                    new MemoryStream(layer),
                    layer.Length,
                    false,
                    root,
                    CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void GivenAnExpandedLayerBeyondTheByteLimit_WhenExtracted_ThenTheLayerIsRejected()
        {
            string root = BuildTemporaryDirectory();
            byte[] layer = BuildTar(("large", new string('x', 128), TarEntryType.RegularFile));
            ImageExtractor extractor = new(16, 8);

            Assert.That(
                async () => await extractor.ExtractLayerAsync(
                    new MemoryStream(layer),
                    layer.Length,
                    false,
                    root,
                    CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void GivenMoreEntriesThanTheLimit_WhenExtracted_ThenTheLayerIsRejected()
        {
            string root = BuildTemporaryDirectory();
            byte[] layer = BuildTar(
                ("one", "1", TarEntryType.RegularFile),
                ("two", "2", TarEntryType.RegularFile));
            ImageExtractor extractor = new(1024, 1);

            Assert.That(
                async () => await extractor.ExtractLayerAsync(
                    new MemoryStream(layer),
                    layer.Length,
                    false,
                    root,
                    CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
        }

        private static byte[] BuildTar(params (string Name, string Content, TarEntryType Type)[] entries)
        {
            using MemoryStream archive = new();
            using (TarWriter writer = new(archive, TarEntryFormat.Pax, true))
            {
                foreach ((string name, string content, TarEntryType type) in entries)
                {
                    PaxTarEntry entry = new(type, name);

                    if (type == TarEntryType.RegularFile)
                    {
                        entry.DataStream = new MemoryStream(Encoding.UTF8.GetBytes(content));
                    }

                    writer.WriteEntry(entry);
                }
            }

            return archive.ToArray();
        }

        private static string BuildTemporaryDirectory()
        {
            string path = Path.Combine(Path.GetTempPath(), "honeygain-extractor", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }
}
