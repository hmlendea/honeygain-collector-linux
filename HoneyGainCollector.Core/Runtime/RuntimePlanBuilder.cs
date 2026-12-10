using System;
using System.Collections.Generic;
using System.IO;

using HoneyGainCollector.Core.Configuration;
using HoneyGainCollector.Core.Processes;
using HoneyGainCollector.Core.Storage;

namespace HoneyGainCollector.Core.Runtime
{
    /// <summary>
    /// Builds the plan that starts the extracted image.
    /// </summary>
    public static class RuntimePlanBuilder
    {
        private const string EntrypointRelativePath = "app/honeygain";
        private const string WorkingDirectoryRelativePath = "app";
        private const string LibraryDirectoryRelativePath = "lib";

        /// <summary>
        /// Gets the relative path of the entry point that the image declares.
        /// </summary>
        public static string Entrypoint => EntrypointRelativePath;

        /// <summary>
        /// Builds the plan of one extracted image version.
        /// </summary>
        /// <param name="imageDirectory">The directory that holds the extracted image.</param>
        /// <returns>The plan that starts the image.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the image does not contain a runnable entry point.</exception>
        public static RuntimeLaunchPlan Build(string imageDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(imageDirectory);

            string runtimeRoot = CollectorPaths.GetRuntimeRoot(imageDirectory);
            string executablePath = Path.Combine(runtimeRoot, EntrypointRelativePath);

            if (!File.Exists(executablePath))
            {
                throw new InvalidOperationException("The extracted image does not contain the expected entry point.");
            }

            return new RuntimeLaunchPlan
            {
                RuntimeRoot = runtimeRoot
            };
        }

        /// <summary>
        /// Adds the command-line arguments and the environment that the image reads.
        /// </summary>
        /// <param name="plan">The plan to extend.</param>
        /// <param name="settings">The settings that hold the credentials.</param>
        public static void ApplyCredentials(RuntimeLaunchPlan plan, CollectorSettings settings)
        {
            ArgumentNullException.ThrowIfNull(plan);
            ArgumentNullException.ThrowIfNull(settings);

            plan.Arguments.Add("-tou-accept");
            plan.Arguments.Add("-email");
            plan.Arguments.Add(settings.EmailAddress);
            plan.Arguments.Add("-pass");
            plan.Arguments.Add(settings.Password);
            plan.Arguments.Add("-device");
            plan.Arguments.Add(settings.DeviceName);

            plan.EnvironmentVariables[CollectorEnvironmentVariables.Email] = settings.EmailAddress;
            plan.EnvironmentVariables[CollectorEnvironmentVariables.Password] = settings.Password;
            plan.EnvironmentVariables[CollectorEnvironmentVariables.DeviceName] = settings.DeviceName;
        }

        /// <summary>
        /// Builds the process request that runs the image natively on Linux.
        /// </summary>
        /// <param name="plan">The plan that describes the image.</param>
        /// <returns>The request that starts the entry point of the image.</returns>
        public static ProcessLaunchRequest BuildProcessRequest(RuntimeLaunchPlan plan)
        {
            ArgumentNullException.ThrowIfNull(plan);
            ArgumentException.ThrowIfNullOrWhiteSpace(plan.RuntimeRoot);

            string entrypoint = Path.Combine(plan.RuntimeRoot, EntrypointRelativePath);
            string? loader = RuntimeLoaderResolver.FindLoader(plan.RuntimeRoot);

            ProcessLaunchRequest request = new()
            {
                ExecutablePath = entrypoint,
                WorkingDirectory = Path.Combine(plan.RuntimeRoot, WorkingDirectoryRelativePath)
            };

            if (loader is not null)
            {
                // The extracted image carries its own glibc loader, so the entry point is started
                // through that loader rather than through the host loader.
                request.ExecutablePath = loader;
                request.Arguments.Add(entrypoint);
            }

            foreach (string argument in plan.Arguments)
            {
                request.Arguments.Add(argument);
            }

            foreach (KeyValuePair<string, string> variable in plan.EnvironmentVariables)
            {
                request.EnvironmentVariables[variable.Key] = variable.Value;
            }

            request.EnvironmentVariables[RuntimeEnvironmentVariables.LibraryPath] = BuildLibraryPath(plan.RuntimeRoot);

            return request;
        }

        private static string BuildLibraryPath(string runtimeRoot)
        {
            List<string> directories = new(RuntimeLoaderResolver.GetLibraryDirectories(runtimeRoot));

            string? inherited = Environment.GetEnvironmentVariable(RuntimeEnvironmentVariables.LibraryPath);

            if (!string.IsNullOrWhiteSpace(inherited))
            {
                directories.Add(inherited);
            }

            directories.Add(Path.Combine(runtimeRoot, LibraryDirectoryRelativePath));

            return string.Join(':', directories);
        }

        /// <summary>
        /// Writes the resolver configuration of the guest file system, so that the image can resolve DNS.
        /// </summary>
        /// <param name="runtimeRoot">The runtime root of the image.</param>
        /// <param name="nameServers">The name servers to record.</param>
        public static void WriteResolverConfig(string runtimeRoot, IEnumerable<string> nameServers)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(runtimeRoot);
            ArgumentNullException.ThrowIfNull(nameServers);

            string etcDirectory = Path.Combine(runtimeRoot, "etc");

            if (!Directory.Exists(etcDirectory))
            {
                return;
            }

            List<string> lines = [];

            foreach (string nameServer in nameServers)
            {
                lines.Add(string.Concat("nameserver ", nameServer));
            }

            File.WriteAllText(
                Path.Combine(etcDirectory, "resolv.conf"),
                string.Concat(string.Join(Environment.NewLine, lines), Environment.NewLine));
        }
    }
}
