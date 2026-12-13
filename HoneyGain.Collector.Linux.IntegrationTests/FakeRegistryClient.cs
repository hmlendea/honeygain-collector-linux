using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Registry;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeRegistryClient : IRegistryClient
    {
        internal string AccessToken { get; set; } = "example-token";

        internal string ImageDigest { get; set; } = "sha256:constracted";

        internal string ManifestPayload { get; set; } =
            "{\"config\":{\"mediaType\":\"application/vnd.docker.container.image.v1+json\",\"digest\":\"sha256:cfg\",\"size\":4},\"layers\":[{\"mediaType\":\"application/vnd.docker.image.rootfs.diff.tar.gzip\",\"size\":42,\"digest\":\"sha256:layer\"}]}";

        internal string Architecture { get; private set; } = string.Empty;

        internal int OpenLayerCalls { get; private set; }

        public Task<string> RequestAccessTokenAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
            => Task.FromResult(AccessToken);

        public Task<ResolvedImageManifest> ResolveManifestAsync(
            ImageRuntimeSettings settings,
            string accessToken,
            string architecture,
            CancellationToken cancellationToken)
        {
            Architecture = architecture;

            return Task.FromResult(new ResolvedImageManifest(
                settings.ImageTag,
                ImageDigest,
                ManifestPayload,
                true));
        }

        public Task<System.IO.Stream> OpenLayerAsync(
            ImageRuntimeSettings settings,
            string accessToken,
            string digest,
            CancellationToken cancellationToken)
        {
            OpenLayerCalls++;

            return Task.FromResult<System.IO.Stream>(
                new System.IO.MemoryStream(new byte[] { 1, 2, 3, 4 }));
        }
    }
}
