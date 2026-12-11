using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.Logging;
using HoneyGainCollector.Core.Registry;
using HoneyGainCollector.Core.Runtime;
using HoneyGainCollector.Core.Service;
using HoneyGainCollector.Core.Storage;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using NuciWeb.HTTP;

namespace HoneyGainCollector
{
    /// <summary>
    /// Composes and runs the collector on Linux.
    /// </summary>
    internal sealed class LinuxCollectorRuntime : IDisposable
    {
        private const int StartupWindowSeconds = 20;

        private readonly CollectorSettings settings;
        private readonly ICollectorLog log;
        private readonly HttpClient httpClient;
        private readonly CollectorPaths paths;
        private readonly RuntimePlatform platform;

        /// <summary>
        /// Initialises a new instance of the <see cref="LinuxCollectorRuntime"/> class.
        /// </summary>
        /// <param name="baseDirectory">The directory that holds the application and settings.</param>
        /// <param name="settings">The effective settings.</param>
        /// <param name="loggerSettings">The logger configuration loaded from appsettings.json.</param>
        public LinuxCollectorRuntime(string baseDirectory, CollectorSettings settings, NuciLoggerSettings loggerSettings)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(loggerSettings);

            this.settings = settings;
            paths = new CollectorPaths(baseDirectory, settings.StorageDirectory);
            platform = RuntimePlatform.FromArchitecture(HostArchitecture.GetName());

            loggerSettings.IsFileOutputEnabled = true;
            loggerSettings.IsWriteFailureTolerated = true;
            loggerSettings.LogFilePath = Path.Combine(paths.LogsDirectory, "collector.log");
            loggerSettings.MaximumRetainedLogFiles = 7;
            loggerSettings.MinimumLevel = LogLevel.Info;

            NuciLogger logger = new(loggerSettings);
            logger.SetSourceContext<LinuxCollectorRuntime>();

            // NuciLog writes only to its file, so the records are also echoed to the standard
            // streams to keep the activity visible while the collector runs in the foreground.
            log = new ConsoleCollectorLog(new CollectorLog(logger));

            httpClient = HttpClientCreator.Create();
            httpClient.Timeout = TimeSpan.FromMinutes(10);
        }

        /// <summary>
        /// Runs the image continuously until cancellation.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the loop.</param>
        /// <returns>A task that completes when the loop ends.</returns>
        public Task RunContinuouslyAsync(CancellationToken cancellationToken)
        {
            IImageExtractor extractor = new ImageExtractor(
                settings.MaximumExtractedBytes,
                settings.MaximumArchiveEntries);

            IRuntimeExecutor executor = new NativeRuntimeExecutor(
                new SystemProcessLauncher(),
                log,
                new NetworkInterfaceNameServerSource());

            ImageCollector collector = new(
                new RegistryClient(httpClient),
                extractor,
                executor,
                log,
                paths,
                platform,
                TimeSpan.FromSeconds(StartupWindowSeconds));

            BackgroundCollector background = new(
                collector,
                new OrchestratorClient(httpClient, log),
                log,
                TimeSpan.FromMinutes(settings.RetryIntervalMinutes));

            return background.RunContinuouslyAsync(settings, cancellationToken);
        }

        /// <inheritdoc/>
        public void Dispose() => httpClient.Dispose();
    }
}