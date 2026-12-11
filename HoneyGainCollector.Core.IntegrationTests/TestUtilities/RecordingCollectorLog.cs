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
        public void WriteInfo(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, status, message, details, null));

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, status, message, details, null));

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, status, message, details, null));

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, Exception exception)
            => entries.Add(new RecordedLogEntry(operation, status, message, [], exception));

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            Exception exception,
            params LogInfo[] details)
            => entries.Add(new RecordedLogEntry(operation, status, message, details, exception));

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, OperationStatus status, string message)
            => entries.Add(new RecordedLogEntry(operation, status, message, [], null));

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message)
            => ReportProgress(operation, status, message, [], null);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => ReportProgress(operation, status, message, details, null);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            double fraction,
            params LogInfo[] details)
            => ReportProgress(operation, status, message, details, fraction);

        private void ReportProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            LogInfo[] details,
            double? fraction)
        {
            entries.Add(new RecordedLogEntry(operation, status, message, details, null));

            CollectorProgress progress = new(message, fraction);
            progressReports.Add(progress);

            ProgressChanged?.Invoke(this, progress);
        }
    }
}