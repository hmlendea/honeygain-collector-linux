using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.Runtime;
using HoneyGainCollector.Core.Service;

namespace HoneyGainCollector.Core.IntegrationTests.TestUtilities
{
    /// <summary>
    /// Returns a scripted sequence of run reports and counts the calls it received.
    /// </summary>
    /// <remarks>
    /// Initialises a new instance of the <see cref="SequenceImageCollector"/> class.
    /// </remarks>
    /// <param name="reports">The reports to return, in order; the last repeats once exhausted.</param>
    public sealed class SequenceImageCollector(params CollectorRunReport[] reports) : IImageCollector
    {
        private readonly Queue<CollectorRunReport> reports = new(reports);

        /// <summary>
        /// Gets the number of runs that were requested.
        /// </summary>
        public int CallCount { get; private set; }

        /// <summary>
        /// Gets the last report that was returned.
        /// </summary>
        public CollectorRunReport LastReport { get; } = reports[reports.Length - 1];

        /// <summary>
        /// Gets the settings that accompanied the last run.
        /// </summary>
        public CollectorSettings LastSettings { get; private set; } = new();

        /// <inheritdoc/>
        public Task<CollectorRunReport> RunAsync(CollectorSettings settings, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            CallCount++;
            LastSettings = settings;

            CollectorRunReport report = LastReport;

            if (reports.Count > 1)
            {
                report = reports.Dequeue();
            }

            return Task.FromResult(report);
        }
    }
}