using System;
using System.Collections.Generic;
using System.Threading;

using HoneyGainCollector.Core.Logging;
using HoneyGainCollector.Core.Processes;
using HoneyGainCollector.Core.Runtime;

using NuciLog.Core;

namespace HoneyGainCollector.Core.UnitTests.TestUtilities
{
    /// <summary>
    /// Records every line that the collector log accepts, without writing to disk.
    /// </summary>
    public sealed class RecordingCollectorLog : ICollectorLog
    {
        private readonly List<string> messages = [];
        private readonly List<CollectorProgress> progressReports = [];

        /// <inheritdoc/>
        public event EventHandler<CollectorProgress>? ProgressChanged;

        /// <summary>
        /// Gets every recorded message, in order.
        /// </summary>
        public IReadOnlyList<string> Messages => messages;

        /// <summary>
        /// Gets every recorded progress report, in order.
        /// </summary>
        public IReadOnlyList<CollectorProgress> ProgressReports => progressReports;

        /// <inheritdoc/>
        public void WriteInfo(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => messages.Add(message);

        /// <inheritdoc/>
        public void WriteWarning(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => messages.Add(message);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => messages.Add(message);

        /// <inheritdoc/>
        public void WriteError(CollectorOperation operation, OperationStatus status, string message, Exception exception)
            => messages.Add(message);

        /// <inheritdoc/>
        public void WriteError(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            Exception exception,
            params LogInfo[] details)
            => messages.Add(message);

        /// <inheritdoc/>
        public void WriteRuntimeOutput(CollectorOperation operation, OperationStatus status, string message)
            => messages.Add(message);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message)
            => ReportProgress(operation, message, (double?)null);

        /// <inheritdoc/>
        public void ReportProgress(CollectorOperation operation, OperationStatus status, string message, params LogInfo[] details)
            => ReportProgress(operation, message, (double?)null);

        /// <inheritdoc/>
        public void ReportProgress(
            CollectorOperation operation,
            OperationStatus status,
            string message,
            double fraction,
            params LogInfo[] details)
            => ReportProgress(operation, message, (double?)fraction);

        private void ReportProgress(CollectorOperation operation, string message, double? fraction)
        {
            messages.Add(message);

            CollectorProgress progress = new(message, fraction);
            progressReports.Add(progress);

            ProgressChanged?.Invoke(this, progress);
        }
    }

    /// <summary>
    /// Represents a scripted native process.
    /// </summary>
    public sealed class RecordingLaunchedProcess : ILaunchedProcess
    {
        private readonly bool terminatesImmediately;

        /// <summary>
        /// Initialises a new instance of the <see cref="RecordingLaunchedProcess"/> class.
        /// </summary>
        /// <param name="terminatesImmediately">Whether the process reports an immediate termination.</param>
        /// <param name="exitCode">The exit code that the process reports.</param>
        internal RecordingLaunchedProcess(bool terminatesImmediately, int exitCode)
        {
            this.terminatesImmediately = terminatesImmediately;
            ExitCode = exitCode;
        }

        /// <inheritdoc/>
        public event EventHandler<ProcessOutputLine>? OutputLineProduced;

        /// <inheritdoc/>
        public bool HasTerminated => terminatesImmediately;

        /// <inheritdoc/>
        public int ExitCode { get; }

        /// <summary>
        /// Gets a value indicating whether termination was requested.
        /// </summary>
        internal bool IsTerminationRequested { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the process was disposed.
        /// </summary>
        internal bool IsDisposed { get; private set; }

        /// <summary>
        /// Raises the output event with the given line.
        /// </summary>
        /// <param name="line">The line that the process wrote.</param>
        internal void EmitOutput(string line)
            => OutputLineProduced?.Invoke(this, new ProcessOutputLine(line));

        /// <inheritdoc/>
        public bool WaitForTermination(TimeSpan timeout) => terminatesImmediately;

        /// <inheritdoc/>
        public void Terminate() => IsTerminationRequested = true;

        /// <inheritdoc/>
        public void Dispose() => IsDisposed = true;
    }

    /// <summary>
    /// Records every process request and returns a scripted process.
    /// </summary>
    public sealed class RecordingProcessLauncher : IProcessLauncher
    {
        private readonly bool terminatesImmediately;
        private readonly int exitCode;

        /// <summary>
        /// Initialises a new instance of the <see cref="RecordingProcessLauncher"/> class.
        /// </summary>
        /// <param name="terminatesImmediately">Whether the process reports an immediate termination.</param>
        /// <param name="exitCode">The exit code that the process reports.</param>
        internal RecordingProcessLauncher(bool terminatesImmediately, int exitCode)
        {
            this.terminatesImmediately = terminatesImmediately;
            this.exitCode = exitCode;
        }

        /// <summary>
        /// Gets the last request that was received.
        /// </summary>
        internal ProcessLaunchRequest? LastRequest { get; private set; }

        /// <summary>
        /// Gets the last process that was produced.
        /// </summary>
        internal RecordingLaunchedProcess? LastProcess { get; private set; }

        /// <inheritdoc/>
        public ILaunchedProcess Start(ProcessLaunchRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            LastRequest = request;

            RecordingLaunchedProcess process = new(terminatesImmediately, exitCode);
            LastProcess = process;

            return process;
        }
    }

    /// <summary>
    /// Supplies a deterministic set of name servers.
    /// </summary>
    public sealed class StubNameServerSource : INameServerSource
    {
        /// <inheritdoc/>
        public IEnumerable<string> GetAddresses()
            => ["192.0.2.1", "198.51.100.1"];
    }
}