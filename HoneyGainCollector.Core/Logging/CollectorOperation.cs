using NuciLog.Core;

namespace HoneyGainCollector.Core.Logging
{
    /// <summary>
    /// Defines the operations that the collector reports.
    /// </summary>
    public sealed class CollectorOperation : Operation
    {
        /// <summary>
        /// Gets the operation of a general collector step.
        /// </summary>
        public static CollectorOperation Collector => new(nameof(Collector));

        /// <summary>
        /// Gets the operation of retrieving the account of the device from the orchestrator.
        /// </summary>
        public static CollectorOperation AccountRetrieval => new(nameof(AccountRetrieval));

        /// <summary>
        /// Gets the operation of resolving the latest image manifest.
        /// </summary>
        public static CollectorOperation ImageResolution => new(nameof(ImageResolution));

        /// <summary>
        /// Gets the operation of downloading and extracting the image layers.
        /// </summary>
        public static CollectorOperation ImageDownload => new(nameof(ImageDownload));

        /// <summary>
        /// Gets the operation of starting and running the image.
        /// </summary>
        public static CollectorOperation ImageExecution => new(nameof(ImageExecution));

        /// <summary>
        /// Gets the operation of pruning the superseded image versions.
        /// </summary>
        public static CollectorOperation ImageRetention => new(nameof(ImageRetention));

        private CollectorOperation(string name)
            : base(name) { }
    }
}
