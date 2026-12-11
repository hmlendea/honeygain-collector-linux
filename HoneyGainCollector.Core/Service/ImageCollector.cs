using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.Logging;
using HoneyGainCollector.Core.Registry;
using HoneyGainCollector.Core.Runtime;
using HoneyGainCollector.Core.Storage;

using NuciLog.Core;

namespace HoneyGainCollector.Core.Service
{
    /// <summary>
    /// Downloads the latest HoneyGain image, extracts it, and starts it.
    /// </summary>
    public sealed class ImageCollector : IImageCollector
    {
        private readonly IRegistryClient registryClient;
        private readonly IImageExtractor extractor;
        private readonly IRuntimeExecutor runtimeExecutor;
        private readonly ICollectorLog log;
        private readonly ICollectorPaths paths;
        private readonly RuntimePlatform platform;
        private readonly TimeSpan startupWindow;

        /// <summary>
        /// Initialises a new instance of the <see cref="ImageCollector"/> class.
        /// </summary>
        /// <param name="registryClient">The client that reads the registry.</param>
        /// <param name="extractor">The extractor that unpacks the image layers.</param>
        /// <param name="runtimeExecutor">The executor that starts the image.</param>
        /// <param name="log">The log that receives the report of every step.</param>
        /// <param name="paths">The directories in which the image and the logs are stored.</param>
        /// <param name="platform">The platform of the device.</param>
        /// <param name="startupWindow">The time during which an immediate failure of the image is detected.</param>
        public ImageCollector(
            IRegistryClient registryClient,
            IImageExtractor extractor,
            IRuntimeExecutor runtimeExecutor,
            ICollectorLog log,
            ICollectorPaths paths,
            RuntimePlatform platform,
            TimeSpan startupWindow)
        {
            ArgumentNullException.ThrowIfNull(registryClient);
            ArgumentNullException.ThrowIfNull(extractor);
            ArgumentNullException.ThrowIfNull(runtimeExecutor);
            ArgumentNullException.ThrowIfNull(log);
            ArgumentNullException.ThrowIfNull(paths);
            ArgumentNullException.ThrowIfNull(platform);

            this.registryClient = registryClient;
            this.extractor = extractor;
            this.runtimeExecutor = runtimeExecutor;
            this.log = log;
            this.paths = paths;
            this.platform = platform;
            this.startupWindow = startupWindow;
        }

        /// <inheritdoc/>
        public async Task<CollectorRunReport> RunAsync(
            CollectorSettings settings,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            settings.Validate();
            paths.EnsureCreated();

            log.ReportProgress(
                CollectorOperation.ImageResolution,
                OperationStatus.InProgress,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Resolving {settings.ImageRepository}:{settings.ImageTag} for {platform.CreateLabel()}."),
                new LogInfo(CollectorLogInfoKey.Repository, settings.ImageRepository),
                new LogInfo(CollectorLogInfoKey.Tag, settings.ImageTag),
                new LogInfo(CollectorLogInfoKey.Platform, platform.CreateLabel()));

            string accessToken = await registryClient
                .RequestAccessTokenAsync(settings, cancellationToken)
                .ConfigureAwait(false);

            ResolvedImageManifest manifest = await registryClient
                .ResolveManifestAsync(settings, accessToken, platform.Architecture, cancellationToken)
                .ConfigureAwait(false);

            log.ReportProgress(
                CollectorOperation.ImageResolution,
                OperationStatus.InProgress,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"The latest image digest is {manifest.Digest}."),
                0,
                new LogInfo(CollectorLogInfoKey.Digest, manifest.Digest));

            string imageDirectory = paths.GetImageDirectory(platform.CreateLabel(), manifest.Digest);
            string runtimeRoot = CollectorPaths.GetRuntimeRoot(imageDirectory);

            bool isUpdate = !File.Exists(Path.Combine(runtimeRoot, RuntimePlanBuilder.Entrypoint));
            long extractedBytes = 0;

            if (isUpdate)
            {
                extractedBytes = await ExtractImageAsync(
                        settings,
                        accessToken,
                        manifest,
                        imageDirectory,
                        runtimeRoot,
                        cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                log.ReportProgress(
                    CollectorOperation.ImageDownload,
                    OperationStatus.Success,
                    "The image of the latest digest is already extracted, so the download was skipped.",
                    1);
            }

            ImageStartResult startResult = StartImage(settings, imageDirectory);

            PersistCurrentImage(imageDirectory);
            RemoveSupersededImages(imageDirectory);

            return new CollectorRunReport(
                manifest.Digest,
                isUpdate,
                extractedBytes,
                startResult.Message,
                startResult.Execution);
        }

        private async Task<long> ExtractImageAsync(
            CollectorSettings settings,
            string accessToken,
            ResolvedImageManifest manifest,
            string imageDirectory,
            string runtimeRoot,
            CancellationToken cancellationToken)
        {
            List<ImageLayer> layers = new(RegistryClient.ParseLayers(manifest.Payload));

            log.ReportProgress(
                CollectorOperation.ImageDownload,
                OperationStatus.InProgress,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Extracting {layers.Count} layers into the new image directory."),
                0,
                new LogInfo(CollectorLogInfoKey.LayerCount, layers.Count));

            Directory.CreateDirectory(imageDirectory);

            long extractedBytes = 0;
            long totalLayerBytes = 0;

            foreach (ImageLayer layer in layers)
            {
                if (IsExtractableLayer(layer))
                {
                    totalLayerBytes += layer.Size;
                }
            }

            for (int index = 0; index < layers.Count; index++)
            {
                ImageLayer layer = layers[index];

                cancellationToken.ThrowIfCancellationRequested();

                if (!IsExtractableLayer(layer))
                {
                    continue;
                }

                long downloadedBefore = extractedBytes;

                log.ReportProgress(
                    CollectorOperation.ImageDownload,
                    OperationStatus.InProgress,
                    string.Create(
                        CultureInfo.InvariantCulture,
                        $"Downloading layer {index + 1} of {layers.Count} ({layer.Digest})."),
                    ComputeFraction(downloadedBefore, totalLayerBytes),
                    new LogInfo(CollectorLogInfoKey.LayerNumber, index + 1),
                    new LogInfo(CollectorLogInfoKey.LayerCount, layers.Count),
                    new LogInfo(CollectorLogInfoKey.Reference, layer.Digest));

                await using Stream layerStream = await registryClient
                    .OpenLayerAsync(settings, accessToken, layer.Digest, cancellationToken)
                    .ConfigureAwait(false);

                extractedBytes += await extractor
                    .ExtractLayerAsync(
                        layerStream,
                        layer.Size,
                        LayerMediaTypeExtensions.IsGzipCompressed(layer.MediaType),
                        runtimeRoot,
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            log.ReportProgress(
                CollectorOperation.ImageDownload,
                OperationStatus.Success,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"The image extracted to {extractedBytes} bytes."),
                1,
                new LogInfo(CollectorLogInfoKey.ByteCount, extractedBytes));

            return extractedBytes;
        }

        private static double ComputeFraction(long done, long total)
        {
            if (total <= 0)
            {
                return 0;
            }

            return Math.Clamp((double)done / total, 0, 1);
        }

        private static bool IsExtractableLayer(ImageLayer layer)
            => LayerMediaTypeExtensions.IsUncompressedTar(layer.MediaType) ||
                LayerMediaTypeExtensions.IsGzipCompressed(layer.MediaType);

        private ImageStartResult StartImage(
            CollectorSettings settings,
            string imageDirectory)
        {
            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(imageDirectory);

            RuntimePlanBuilder.ApplyCredentials(plan, settings);

            log.ReportProgress(
                CollectorOperation.ImageExecution,
                OperationStatus.Started,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Running the image through {runtimeExecutor.Description}."));

            IRuntimeExecution execution = runtimeExecutor.Start(plan);

            if (execution.WaitForStartup(startupWindow))
            {
                string failure = string.Create(
                    CultureInfo.InvariantCulture,
                    $"The image exited during start-up with code {execution.ExitCode}.");

                log.WriteWarning(CollectorOperation.ImageExecution, OperationStatus.Failure, failure);
                execution.Dispose();

                return new ImageStartResult(failure, null);
            }

            return new ImageStartResult("The image is running.", execution);
        }

        private void PersistCurrentImage(string imageDirectory)
        {
            try
            {
                File.WriteAllText(paths.CurrentImagePointerPath, imageDirectory);
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException)
            {
                log.WriteWarning(
                    CollectorOperation.ImageRetention,
                    OperationStatus.Failure,
                    "The active image directory could not be recorded.");
            }
        }

        private void RemoveSupersededImages(string imageDirectory)
        {
            string label = Path.GetFileName(imageDirectory);

            int removed = new LocalImageInventory(paths).RetainOnly(label);

            if (removed <= 0)
            {
                return;
            }

            log.WriteInfo(
                CollectorOperation.ImageRetention,
                OperationStatus.Success,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Removed {removed} superseded image version(s), so only the latest one is kept."),
                new LogInfo(CollectorLogInfoKey.RemovedCount, removed));
        }
    }
}