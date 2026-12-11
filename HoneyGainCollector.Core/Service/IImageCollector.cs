using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;

namespace HoneyGainCollector.Core.Service
{
    /// <summary>
    /// Downloads the latest image and runs it.
    /// </summary>
    public interface IImageCollector
    {
        /// <summary>
        /// Downloads the latest image, extracts it when it changed, and runs it.
        /// </summary>
        /// <param name="settings">The settings that describe the image and the credentials.</param>
        /// <param name="cancellationToken">The token that cancels the run.</param>
        /// <returns>The report of the run.</returns>
        public Task<CollectorRunReport> RunAsync(CollectorSettings settings, CancellationToken cancellationToken);
    }
}