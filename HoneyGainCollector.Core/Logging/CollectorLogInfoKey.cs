using NuciLog.Core;

namespace HoneyGainCollector.Core.Logging
{
    /// <summary>
    /// Defines the structured fields that the collector records.
    /// </summary>
    public sealed class CollectorLogInfoKey : LogInfoKey
    {
        /// <summary>
        /// Gets the key of the device name.
        /// </summary>
        public static CollectorLogInfoKey DeviceName => new(nameof(DeviceName));

        /// <summary>
        /// Gets the key of the e-mail address of the retrieved account.
        /// </summary>
        public static CollectorLogInfoKey EmailAddress => new(nameof(EmailAddress), true);

        /// <summary>
        /// Gets the key of the image repository.
        /// </summary>
        public static CollectorLogInfoKey Repository => new(nameof(Repository));

        /// <summary>
        /// Gets the key of the image tag.
        /// </summary>
        public static CollectorLogInfoKey Tag => new(nameof(Tag));

        /// <summary>
        /// Gets the key of the image platform.
        /// </summary>
        public static CollectorLogInfoKey Platform => new(nameof(Platform));

        /// <summary>
        /// Gets the key of the image digest.
        /// </summary>
        public static CollectorLogInfoKey Digest => new(nameof(Digest));

        /// <summary>
        /// Gets the key of the referenced layer or image.
        /// </summary>
        public static CollectorLogInfoKey Reference => new(nameof(Reference));

        /// <summary>
        /// Gets the key of the layer count.
        /// </summary>
        public static CollectorLogInfoKey LayerCount => new(nameof(LayerCount));

        /// <summary>
        /// Gets the key of the current layer number.
        /// </summary>
        public static CollectorLogInfoKey LayerNumber => new(nameof(LayerNumber));

        /// <summary>
        /// Gets the key of a byte count.
        /// </summary>
        public static CollectorLogInfoKey ByteCount => new(nameof(ByteCount));

        /// <summary>
        /// Gets the key of a process exit code.
        /// </summary>
        public static CollectorLogInfoKey ExitCode => new(nameof(ExitCode));

        /// <summary>
        /// Gets the key of the retry interval, in minutes.
        /// </summary>
        public static CollectorLogInfoKey RetryMinutes => new(nameof(RetryMinutes));

        /// <summary>
        /// Gets the key of the number of removed image versions.
        /// </summary>
        public static CollectorLogInfoKey RemovedCount => new(nameof(RemovedCount));

        private CollectorLogInfoKey(string name)
            : base(name) { }

        private CollectorLogInfoKey(string name, bool isSensitive)
            : base(name, isSensitive) { }
    }
}
