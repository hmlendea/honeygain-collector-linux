using System;

using NuciLog.Core;

namespace HoneyGainCollector.Core.Logging
{
    /// <summary>
    /// Records the lines of the collector through a NuciLog logger and publishes their progress.
    /// </summary>
    public sealed class CollectorLog : ICollectorLog
    {
        private readonly ILogger logger;

        /// <inheritdoc/>
        public event EventHandler<CollectorProgress>? ProgressChanged;

        /// <summary>
        /// Initialises a new instance of the <see cref="CollectorLog"/> class.
        /// </summary>
        /// <param name="logger">The NuciLog logger that receives the records.</param>
        public CollectorLog(ILogger logger)
        {
            ArgumentNullException.ThrowIfNull(logger);

            this.logger = logger;
        }

        /// <inheritdoc/>
        public void WriteInfo(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => logger.Info(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => logger.Warn(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => logger.Error(operation, status, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, Exception exception)
            => logger.Error(operation, status, message, exception);

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            Exception exception,
            params LogInfo[] details)
            => logger.Error(operation, status, message, exception, details);

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, OperationStatus status, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            logger.Info(operation, status, message);
        }

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message)
            => PublishProgress(operation, status, message, null, []);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => PublishProgress(operation, status, message, null, details);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            double fraction,
            params LogInfo[] details)
            => PublishProgress(operation, status, message, fraction, details);

        private void PublishProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            double? fraction,
            LogInfo[] details)
        {
            double? resolvedFraction = null;

            if (fraction is not null)
            {
                resolvedFraction = Math.Clamp(fraction.Value, 0, 1);
            }

            CollectorProgress progress = new(message, resolvedFraction);

            WriteInfo(operation, status, message, details);

            ProgressChanged?.Invoke(this, progress);
        }
    }
}