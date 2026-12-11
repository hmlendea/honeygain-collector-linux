using System;

using HoneyGainCollector.Core.Logging;

using NuciLog.Core;

namespace HoneyGainCollector
{
    /// <summary>
    /// Forwards every record to the file log and echoes it to the standard streams.
    /// </summary>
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
        public void WriteInfo(CollectorOperation operation, string message, params LogInfo[] details)
        {
            log.WriteInfo(operation, message, details);
            Console.WriteLine(message);
        }

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, string message, params LogInfo[] details)
        {
            log.WriteWarning(operation, message, details);
            Console.WriteLine(message);
        }

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, params LogInfo[] details)
        {
            log.WriteError(operation, message, details);
            Console.Error.WriteLine(message);
        }

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, Exception exception)
        {
            log.WriteError(operation, message, exception);
            Console.Error.WriteLine(message);
        }

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            string message,
            Exception exception,
            params LogInfo[] details)
        {
            log.WriteError(operation, message, exception, details);
            Console.Error.WriteLine(message);
        }

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, string message)
        {
            log.WriteRuntimeOutput(operation, message);

            if (!string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine(message);
            }
        }

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message)
            => log.ReportProgress(operation, message);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message, params LogInfo[] details)
            => log.ReportProgress(operation, message, details);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            string message,
            double fraction,
            params LogInfo[] details)
            => log.ReportProgress(operation, message, fraction, details);
    }
}