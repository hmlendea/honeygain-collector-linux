using System;

using HoneyGain.ImageRuntime.Logging;

using NuciLog.Core;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeImageRuntimeLog : IImageRuntimeLog
    {
        public event EventHandler<ImageRuntimeProgress>? ProgressChanged;

        public void WriteInfo(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            params LogInfo[] details)
        {
        }

        public void WriteWarning(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            params LogInfo[] details)
        {
        }

        public void WriteError(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            params LogInfo[] details)
        {
        }

        public void WriteError(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            Exception exception)
        {
        }

        public void WriteError(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            Exception exception,
            params LogInfo[] details)
        {
        }

        public void WriteRuntimeOutput(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message)
        {
        }

        public void ReportProgress(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message)
        {
        }

        public void ReportProgress(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            params LogInfo[] details)
        {
        }

        public void ReportProgress(
            ImageRuntimeOperation operation,
            OperationStatus status,
            string message,
            double fraction,
            params LogInfo[] details)
        {
        }
    }
}
