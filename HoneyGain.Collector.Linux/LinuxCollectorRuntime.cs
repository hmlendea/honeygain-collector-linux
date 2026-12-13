using System;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Logging;
using HoneyGain.ImageRuntime.Processes;
using HoneyGain.ImageRuntime.Registry;
using HoneyGain.ImageRuntime.Runtime;
using HoneyGain.ImageRuntime.Service;
using HoneyGain.ImageRuntime.Storage;

using HoneyGain.Orchestrator.Client.Configuration;
using HoneyGain.Orchestrator.Client.Service;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using NuciWeb.HTTP;

namespace HoneyGain.Collector.Linux
{
    /// <summary>
    /// Composes and runs the image runtime on Linux.
    /// </summary>
    internal sealed class LinuxCollectorRuntime : ILinuxCollectorRuntime
    {
        private const int StartupWindowSeconds = 20;

        private readonly ImageRuntimeSettings settings;
        private readonly OrchestratorSettings orchestratorSettings;
        private readonly IImageRuntimeLog log;
        private readonly ILogger logger;
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initialises a new instance of the <see cref="LinuxCollectorRuntime"/> class.
        /// </summary>
        /// <param name="baseDirectory">The directory that holds the application and settings.</param>
        /// <param name="settings">The effective image runtime settings.</param>
        /// <param name="orchestratorSettings">The endpoint and device settings used to retrieve the account.</param>
        /// <param name="loggerSettings">The logger configuration loaded from appsettings.json.</param>
        public LinuxCollectorRuntime(
            string baseDirectory,
            ImageRuntimeSettings settings,
            OrchestratorSettings orchestratorSettings,
            NuciLoggerSettings loggerSettings)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(orchestratorSettings);
            ArgumentNullException.ThrowIfNull(loggerSettings);

            this.settings = settings;
            this.orchestratorSettings = orchestratorSettings;
            ImageRuntimePaths paths = new(baseDirectory, settings.StorageDirectory);
            paths.EnsureCreated();

            if (string.IsNullOrWhiteSpace(loggerSettings.LogFilePath))
            {
                loggerSettings.LogFilePath = "honeygain-collector-linux.log";
            }

            if (!Path.IsPathFullyQualified(loggerSettings.LogFilePath))
            {
                loggerSettings.LogFilePath = Path.GetFullPath(
                    loggerSettings.LogFilePath,
                    paths.LogsDirectory);
            }

            loggerSettings.IsFileOutputEnabled = true;
            loggerSettings.IsWriteFailureTolerated = true;

            NuciLogger loggerInstance = new(loggerSettings);
            loggerInstance.SetSourceContext<LinuxCollectorRuntime>();
            logger = loggerInstance;
            log = new ImageRuntimeLog(loggerInstance);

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
            ImageRuntimePaths paths = new(AppContext.BaseDirectory, settings.StorageDirectory);
            RuntimePlatform platform = RuntimePlatform.FromArchitecture(GetImageArchitecture());
            IRuntimeExecutor executor = new NativeRuntimeExecutor(
                new SystemProcessLauncher(),
                log,
                new NetworkInterfaceNameServerSource());
            IImageRunner runner = new ImageRunner(
                new RegistryClient(httpClient),
                new ImageExtractor(settings.MaximumExtractedBytes, settings.MaximumArchiveEntries),
                executor,
                log,
                paths,
                platform,
                TimeSpan.FromSeconds(StartupWindowSeconds));
            IImageRunner credentialRunner = new CredentialApplyingImageRunner(
                runner,
                new OrchestratorClient(httpClient, logger),
                orchestratorSettings);
            IBackgroundImageRunner background = new BackgroundImageRunner(
                credentialRunner,
                log,
                TimeSpan.FromMinutes(settings.RetryIntervalMinutes));

            return background.RunContinuouslyAsync(settings, cancellationToken);
        }

        /// <inheritdoc/>
        public void Dispose() => httpClient.Dispose();

        private static string GetImageArchitecture()
            => RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.Arm => "arm",
                Architecture.Arm64 => "arm64",
                Architecture.X64 => "amd64",
                _ => throw new PlatformNotSupportedException(
                    "The current Linux architecture is not supported by the HoneyGain image.")
            };
    }
}
