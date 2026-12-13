using System;
using System.Threading;
using System.Threading.Tasks;

namespace HoneyGain.Collector.Linux
{
    internal interface ILinuxCollectorRuntime : IDisposable
    {
        Task RunContinuouslyAsync(CancellationToken cancellationToken);
    }
}
