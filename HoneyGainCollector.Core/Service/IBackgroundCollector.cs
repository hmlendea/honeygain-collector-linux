using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;

namespace HoneyGainCollector.Core.Service
{
    /// <summary>
    /// Repeats the collector run and applies the retry interval.
    /// </summary>
    public interface IBackgroundCollector
    {
        /// <summary>
        /// Runs the image repeatedly until cancellation.
        /// </summary>
        /// <param name="settings">The settings of the collector.</param>
        /// <param name="cancellationToken">The token that cancels the loop.</param>
        public Task RunContinuouslyAsync(CollectorSettings settings, CancellationToken cancellationToken);
    }
}