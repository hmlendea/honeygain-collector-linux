using HoneyGainCollector.Core.Runtime;

namespace HoneyGainCollector.Core.Service
{
    /// <summary>
    /// Describes the outcome of one collector run and the image that it started.
    /// </summary>
    /// <param name="ImageDigest">The digest of the image that was used.</param>
    /// <param name="IsUpdate">Whether the image differs from the image of the previous run.</param>
    /// <param name="ExtractedBytes">The number of bytes that the image extracted to.</param>
    /// <param name="Message">A human-readable description of the outcome.</param>
    /// <param name="Execution">The running image, or null when start-up failed.</param>
    public sealed record CollectorRunReport(
        string ImageDigest,
        bool IsUpdate,
        long ExtractedBytes,
        string Message,
        IRuntimeExecution? Execution);
}