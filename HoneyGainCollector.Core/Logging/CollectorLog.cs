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
        public void WriteInfo(CollectorOperation operation, string message, params LogInfo[] details)
            => logger.Info(operation, message, details);

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, string message, params LogInfo[] details)
            => logger.Warn(operation, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, params LogInfo[] details)
            => logger.Error(operation, message, details);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, string message, Exception exception)
            => logger.Error(operation, message, exception);

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            string message,
            Exception exception,
            params LogInfo[] details)
            => logger.Error(operation, message, exception, details);

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            logger.Info(operation, message);
        }

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message)
            => PublishProgress(operation, message, null, []);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, string message, params LogInfo[] details)
            => PublishProgress(operation, message, null, details);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            string message,
            double fraction,
            params LogInfo[] details)
            => PublishProgress(operation, message, fraction, details);

        private void PublishProgress(
            CollectorOperation operation,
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

            WriteInfo(operation, message, details);

            ProgressChanged?.Invoke(this, progress);
        }
    }
}