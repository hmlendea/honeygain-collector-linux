using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class RecordingHttpHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode statusCode;
        private readonly string responseBody;

        internal RecordingHttpHandler(HttpStatusCode statusCode, string responseBody)
        {
            this.statusCode = statusCode;
            this.responseBody = responseBody;
        }

        internal string LastUri { get; private set; } = string.Empty;

        internal string LastAuthorisation { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            LastUri = request.RequestUri?.ToString() ?? string.Empty;
            LastAuthorisation = request.Headers.Authorization?.ToString() ?? string.Empty;

            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseBody),
            });
        }
    }
}
