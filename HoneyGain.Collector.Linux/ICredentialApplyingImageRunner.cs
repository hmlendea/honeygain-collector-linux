using HoneyGain.ImageRuntime.Service;

namespace HoneyGain.Collector.Linux
{
    /// <summary>
    /// Applies an orchestrator account before running an image.
    /// </summary>
    internal interface ICredentialApplyingImageRunner : IImageRunner
    {
    }
}
