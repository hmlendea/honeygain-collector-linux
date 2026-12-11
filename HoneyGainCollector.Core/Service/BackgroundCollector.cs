using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.Logging;
using HoneyGainCollector.Core.Runtime;

using NuciLog.Core;

namespace HoneyGainCollector.Core.Service
{
    /// <summary>
    /// Starts the image once, leaves it running, and restarts it after a configurable delay when it terminates.
    /// </summary>
    public sealed class BackgroundCollector : IBackgroundCollector
    {
        private readonly IImageCollector collector;
        private readonly IAccountSource accountSource;
        private readonly ICollectorLog log;
        private readonly TimeSpan retryInterval;

        /// <summary>
        /// Initialises a new instance of the <see cref="BackgroundCollector"/> class.
        /// </summary>
        /// <param name="collector">The collector that starts one image run.</param>
        /// <param name="accountSource">The source that assigns an account to the device before every run.</param>
        /// <param name="log">The log that receives every step.</param>
        /// <param name="retryInterval">The interval between retries after a failure.</param>
        public BackgroundCollector(
            IImageCollector collector,
            IAccountSource accountSource,
            ICollectorLog log,
            TimeSpan retryInterval)
        {
            ArgumentNullException.ThrowIfNull(collector);
            ArgumentNullException.ThrowIfNull(accountSource);
            ArgumentNullException.ThrowIfNull(log);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(retryInterval.TotalMinutes);

            this.collector = collector;
            this.accountSource = accountSource;
            this.log = log;
            this.retryInterval = retryInterval;
        }

        /// <summary>
        /// Runs the image repeatedly until cancellation.
        /// </summary>
        /// <param name="settings">The settings of the collector.</param>
        /// <param name="cancellationToken">The token that cancels the loop.</param>
        public async Task RunContinuouslyAsync(
            CollectorSettings settings,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(settings);

            while (!cancellationToken.IsCancellationRequested)
            {
                if (!await TryAssignAccountAsync(settings, cancellationToken).ConfigureAwait(false))
                {
                    await DelayOrCancel(retryInterval, cancellationToken).ConfigureAwait(false);

                    continue;
                }

                CollectorRunReport report = await collector
                    .RunAsync(settings, cancellationToken)
                    .ConfigureAwait(false);

                // A running image reports a complete, determinate step so that the interface stops
                // indicating an indeterminate start-up; a failed one stays indeterminate until the retry.
                if (report.Execution is null)
                {
                    log.ReportProgress(
                        CollectorOperation.Collector,
                        OperationStatus.Failure,
                        report.Message,
                        new LogInfo(CollectorLogInfoKey.Digest, report.ImageDigest));

                    log.ReportProgress(
                        CollectorOperation.Collector,
                        OperationStatus.Failure,
                        string.Create(
                            CultureInfo.InvariantCulture,
                            $"{report.Message} Retrying in {retryInterval.TotalMinutes} minutes."),
                        new LogInfo(CollectorLogInfoKey.RetryMinutes, retryInterval.TotalMinutes));

                    await DelayOrCancel(retryInterval, cancellationToken).ConfigureAwait(false);

                    continue;
                }

                log.ReportProgress(
                    CollectorOperation.Collector,
                    OperationStatus.Success,
                    report.Message,
                    1d,
                    new LogInfo(CollectorLogInfoKey.Digest, report.ImageDigest));

                IRuntimeExecution execution = report.Execution;

                bool exited = await WaitForExitOrCancelAsync(
                        execution,
                        cancellationToken)
                    .ConfigureAwait(false);

                execution.Dispose();

                if (!exited)
                {
                    break;
                }

                log.ReportProgress(
                    CollectorOperation.Collector,
                    OperationStatus.Success,
                    string.Create(
                        CultureInfo.InvariantCulture,
                        $"The image exited with code {execution.ExitCode}. Restarting in {retryInterval.TotalMinutes} minutes."),
                    new LogInfo(CollectorLogInfoKey.ExitCode, execution.ExitCode),
                    new LogInfo(CollectorLogInfoKey.RetryMinutes, retryInterval.TotalMinutes));

                await DelayOrCancel(retryInterval, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task<bool> TryAssignAccountAsync(
            CollectorSettings settings,
            CancellationToken cancellationToken)
        {
            try
            {
                AccountCredentials account = await accountSource
                    .GetAccountAsync(settings, cancellationToken)
                    .ConfigureAwait(false);

                settings.EmailAddress = account.EmailAddress;
                settings.Password = account.Password;

                return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return false;
            }
            catch (Exception exception)
            {
                string failure = string.Create(
                    CultureInfo.InvariantCulture,
                    $"The account could not be retrieved. Retrying in {retryInterval.TotalMinutes} minutes.");

                log.WriteError(CollectorOperation.AccountRetrieval, OperationStatus.Failure, failure, exception);
                log.ReportProgress(
                    CollectorOperation.Collector,
                    OperationStatus.Failure,
                    failure,
                    new LogInfo(CollectorLogInfoKey.RetryMinutes, retryInterval.TotalMinutes));

                return false;
            }
        }

        private static async Task<bool> WaitForExitOrCancelAsync(
            IRuntimeExecution execution,
            CancellationToken cancellationToken)
        {
            TaskCompletionSource<bool> completionSource = new();

            void handler(object? sender, int exitCode) => completionSource.TrySetResult(true);

            execution.Terminated += handler;

            try
            {
                await Task.WhenAny(
                        completionSource.Task,
                        Task.Delay(Timeout.Infinite, cancellationToken))
                    .ConfigureAwait(false);

                return !cancellationToken.IsCancellationRequested && completionSource.Task.IsCompleted;
            }
            finally
            {
                execution.Terminated -= handler;
            }
        }

        private static async Task DelayOrCancel(TimeSpan delay, CancellationToken cancellationToken)
        {
            try
            {
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
            }
            catch (TaskCanceledException)
            {
                // Cancellation ends the background loop.
                return;
            }
        }
    }
}