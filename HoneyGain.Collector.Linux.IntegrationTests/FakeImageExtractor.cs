using System.IO;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Storage;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeImageExtractor : IImageExtractor
    {
        private readonly System.Exception? failure;

        internal FakeImageExtractor(System.Exception? failure = null)
        {
            this.failure = failure;
        }

        internal int Calls { get; private set; }

        internal long LastCompressedSize { get; private set; }

        internal bool LastWasGzip { get; private set; }

        internal string LastRuntimeRoot { get; private set; } = string.Empty;

        public Task<long> ExtractLayerAsync(
            Stream layerStream,
            long compressedSize,
            bool isGzipCompressed,
            string runtimeRoot,
            CancellationToken cancellationToken)
        {
            Calls++;
            LastCompressedSize = compressedSize;
            LastWasGzip = isGzipCompressed;
            LastRuntimeRoot = runtimeRoot;

            if (failure is not null)
            {
                return Task.FromException<long>(failure);
            }

            Directory.CreateDirectory(Path.Combine(runtimeRoot, "app"));
            File.WriteAllText(Path.Combine(runtimeRoot, "app", "honeygain"), "#!/bin/sh\n");

            return Task.FromResult(compressedSize);
        }
    }
}
