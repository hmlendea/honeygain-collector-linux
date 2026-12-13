using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class OrchestratorClientTests
    {
        [Test]
        public async Task GivenAValidAccountResponse_WhenTheAccountIsRequested_ThenCredentialsAndHeadersAreMapped()
        {
            RecordingHttpHandler handler = new(
                HttpStatusCode.OK,
                "{\"email\":\"testy@example.com\",\"password\":\"example-password\"}");
            OrchestratorClient client = new(new HttpClient(handler), new FakeImageRuntimeLog());

            AccountCredentials account = await client.GetAccountAsync(BuildSettings(), CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(account.EmailAddress, Is.EqualTo("testy@example.com"));
                Assert.That(account.Password, Is.EqualTo("example-password"));
                Assert.That(handler.LastUri, Does.Contain("/Devices/Angetenar"));
                Assert.That(handler.LastAuthorisation, Is.EqualTo("Bearer example-api-key"));
            });
        }

        [TestCase(HttpStatusCode.Unauthorized)]
        [TestCase(HttpStatusCode.NotFound)]
        [TestCase(HttpStatusCode.InternalServerError)]
        public void GivenAnUnsuccessfulResponse_WhenTheAccountIsRequested_ThenTheAccountIsRejected(
            HttpStatusCode statusCode)
        {
            OrchestratorClient client = new(
                new HttpClient(new RecordingHttpHandler(statusCode, "{}")),
                new FakeImageRuntimeLog());

            Assert.That(
                async () => await client.GetAccountAsync(BuildSettings(), CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void GivenAnEmptyAccountResponse_WhenTheAccountIsRequested_ThenTheAccountIsRejected()
        {
            OrchestratorClient client = new(
                new HttpClient(new RecordingHttpHandler(HttpStatusCode.OK, "{}")),
                new FakeImageRuntimeLog());

            Assert.That(
                async () => await client.GetAccountAsync(BuildSettings(), CancellationToken.None),
                Throws.TypeOf<InvalidOperationException>());
        }

        private static ImageRuntimeSettings BuildSettings()
            => new()
            {
                DeviceName = "Angetenar",
                OrchestratorApiKey = "example-api-key",
                OrchestratorUrl = "https://example.com",
            };
    }
}
