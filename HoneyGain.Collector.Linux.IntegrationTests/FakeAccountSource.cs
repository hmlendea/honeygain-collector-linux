using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Service;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeAccountSource : IAccountSource
    {
        internal int Calls { get; private set; }

        public Task<AccountCredentials> GetAccountAsync(
            ImageRuntimeSettings settings,
            CancellationToken cancellationToken)
        {
            Calls++;

            return Task.FromResult(new AccountCredentials("testy@example.com", "example-password"));
        }
    }
}
