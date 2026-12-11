using System;
using System.Runtime.InteropServices;

namespace HoneyGainCollector
{
    /// <summary>
    /// Resolves the name of the processor architecture on which the host runs.
    /// </summary>
    internal static class HostArchitecture
    {
        /// <summary>
        /// Gets the architecture name that the image registry understands.
        /// </summary>
        /// <returns>The architecture name, such as <c>aarch64</c>.</returns>
        /// <exception cref="PlatformNotSupportedException">Thrown when the architecture is not supported by the image.</exception>
        public static string GetName()
        {
            if (RuntimeInformation.ProcessArchitecture == Architecture.Arm)
            {
                return "armv7l";
            }

            if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
            {
                return "aarch64";
            }

            if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
            {
                return "x86_64";
            }

            throw new PlatformNotSupportedException(
                "The current Linux architecture is not supported by the HoneyGain image.");
        }
    }
}