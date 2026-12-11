using System;

using HoneyGainCollector.Core.Logging;

using NuciLog.Core;

namespace HoneyGainCollector
{
    /// <summary>
    /// Forwards every record to the file log and echoes runtime output to the standard streams.
    /// </summary>
    /// <remarks>
    /// NuciLog already writes every record to the standard output, so this decorator echoes only the
    /// runtime output that NuciLog cannot classify and never duplicates a collector record.
    /// </remarks>
    internal sealed class ConsoleCollectorLog : ICollectorLog
    {
        private readonly ICollectorLog log;

        /// <inheritdoc/>
        public event EventHandler<CollectorProgress>? ProgressChanged
        {
            add => log.ProgressChanged += value;
            remove => log.ProgressChanged -= value;
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="ConsoleCollectorLog"/> class.
        /// </summary>
        /// <param name="log">The file log that receives every record.</param>
        public ConsoleCollectorLog(ICollectorLog log)
        {
            ArgumentNullException.ThrowIfNull(log);

            this.log = log;
        }

        /// <inheritdoc/>
        public void WriteInfo(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => log.WriteInfo(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => log.WriteWarning(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => log.WriteError(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, Exception exception)
            => log.WriteError(operation, status, message, exception);

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            Exception exception,
            params LogInfo[] details)
            => log.WriteError(operation, status, message, exception, details);

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, OperationStatus status, string message)
        {
            log.WriteRuntimeOutput(operation, status, message);

            if (!string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine(message);
            }
        }

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message)
            => log.ReportProgress(operation, status, message);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => log.ReportProgress(operation, status, message, details);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            double fraction,
            params LogInfo[] details)
            => log.ReportProgress(operation, status, message, fraction, details);
    }
}