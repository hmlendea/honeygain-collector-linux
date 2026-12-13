using System;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeImageRunner : IImageRunner
    {
        internal int Calls { get; private set; }

        internal ImageRunReport Report { get; set; } =
            new("sha256:constracted", true, 42, "The image is running.", null);

        public Task<ImageRunReport> RunAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            Calls++;

            return Task.FromResult(Report);
        }
    }
}
