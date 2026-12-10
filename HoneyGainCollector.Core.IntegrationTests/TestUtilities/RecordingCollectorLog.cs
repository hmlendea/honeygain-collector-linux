using System;
using System.Collections.Generic;

using HoneyGainCollector.Core.Logging;

using NuciLog.Core;

namespace HoneyGainCollector.Core.IntegrationTests.TestUtilities
{
    /// <summary>
    /// Records every line and every progress report without writing to disk.
    /// </summary>
    public sealed class RecordingCollectorLog : ICollectorLog
    {
        private readonly List<RecordedLogEntry> entries = [];
        private readonly List<CollectorProgress> progressReports = [];

        /// <inheritdoc/>
        public event EventHandler<CollectorProgress>? ProgressChanged;

        /// <summary>
        /// Gets every recorded line, in order.
        /// </summary>
        public IReadOnlyList<RecordedLogEntry> Entries => entries;

        /// <summary>
        /// Gets every recorded progress report, in order.
        /// </summary>
        public IReadOnlyList<CollectorProgress> ProgressReports => progressReports;

        /// <inheritdoc/>
        public void WriteInfo(CollectorOperation operation, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, message, details, null));

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, message, details, null));

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, message, details, null));

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, Exception exception)
            => entries.Add(new RecordedLogEntry(operation, message, [], exception));

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            string message,
            Exception exception,
            params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, message, details, exception));

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, string message)
            => entries.Add(new RecordedLogEntry(operation, message, [], null));

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message)
            => ReportProgress(operation, message, [], null);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message, params LogInfo[] details)
            => ReportProgress(operation, message, details, null);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            string message,
            double fraction,
            params LogInfo[] details)
            => ReportProgress(operation, message, details, fraction);

        private void ReportProgress(
            CollectorOperation operation,
            string message,
            LogInfo[] details,
            double? fraction)
        {
            entries.Add(new RecordedLogEntry(operation, message, details, null));

            CollectorProgress progress = new(message, fraction);
            progressReports.Add(progress);

            ProgressChanged?.Invoke(this, progress);
        }
    }
}