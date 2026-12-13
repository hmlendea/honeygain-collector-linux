using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Registry;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class RegistryClientTests
    {
        [Test]
        public void GivenRegistrySettings_WhenAddressesAreBuilt_ThenTheyContainRepositoryAndDigest()
        {
            ImageRuntimeSettings settings = BuildSettings();

            Assert.Multiple(() =>
            {
                Assert.That(RegistryAddressFactory.CreateTokenAddress(settings).ToString(), Does.Contain("auth.example.com"));
                Assert.That(RegistryAddressFactory.CreateManifestAddress(settings, "latest").ToString(), Does.Contain("honeygain/honeygain"));
                Assert.That(RegistryAddressFactory.CreateBlobAddress(settings, "sha256:abc").ToString(), Does.Contain("sha256:abc"));
            });
        }

        [Test]
        public async Task GivenTokenResponse_WhenRequested_ThenBearerTokenIsReturned()
        {
            using HttpClient client = CreateClient((request, cancellationToken) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"token\":\"example-token\"}"),
                }));
            RegistryClient registry = new(client);

            string token = await registry.RequestAccessTokenAsync(BuildSettings(), CancellationToken.None);

            Assert.That(token, Is.EqualTo("example-token"));
        }

        [Test]
        public async Task GivenManifestResponse_WhenResolved_ThenTheMatchingPlatformDigestIsReturned()
        {
            using HttpClient client = CreateClient((request, cancellationToken) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"manifests\":[{\"mediaType\":\"application/vnd.docker.distribution.manifest.v2+json\",\"digest\":\"sha256:amd64\",\"platform\":{\"architecture\":\"amd64\",\"os\":\"linux\"}}]}"),
                }));
            RegistryClient registry = new(client);

            ResolvedImageManifest result = await registry.ResolveManifestAsync(
                BuildSettings(),
                "example-token",
                "amd64",
                CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(result.Digest, Is.EqualTo("sha256:amd64"));
                Assert.That(result.IsPlatformSpecific, Is.True);
            });
        }

        [Test]
        public void GivenLayerManifest_WhenParsed_ThenLayerMetadataIsReturned()
        {
            ImageLayer[] layers = [.. RegistryClient.ParseLayers("{\"layers\":[{\"mediaType\":\"application/vnd.docker.image.rootfs.diff.tar.gzip\",\"size\":42,\"digest\":\"sha256:layer\"}]}")];

            Assert.Multiple(() =>
            {
                Assert.That(layers, Has.Length.EqualTo(1));
                Assert.That(layers[0].Digest, Is.EqualTo("sha256:layer"));
                Assert.That(layers[0].Size, Is.EqualTo(42));
                Assert.That(layers[0].MediaType, Does.Contain("gzip"));
            });
        }

        [TestCase(HttpStatusCode.Unauthorized)]
        [TestCase(HttpStatusCode.InternalServerError)]
        public void GivenFailedTokenResponse_WhenRequested_ThenAnHttpExceptionIsRaised(HttpStatusCode statusCode)
        {
            using HttpClient client = CreateClient((request, cancellationToken) =>
                Task.FromResult(new HttpResponseMessage(statusCode)));
            RegistryClient registry = new(client);

            Assert.That(
                async () => await registry.RequestAccessTokenAsync(BuildSettings(), CancellationToken.None),
                Throws.TypeOf<HttpRequestException>());
        }

        private static HttpClient CreateClient(
            Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            => new(new DelegateHandler(handler));

        private static ImageRuntimeSettings BuildSettings()
            => new()
            {
                RegistryHost = "registry.example.com",
                RegistryAuthenticationHost = "auth.example.com",
                RegistryServiceName = "registry.example.com",
                ImageRepository = "honeygain/honeygain",
                ImageTag = "latest",
            };
    }
}
