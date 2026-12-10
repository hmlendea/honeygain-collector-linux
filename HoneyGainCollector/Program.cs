using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using HoneyGainCollector.Core.Configuration;

namespace HoneyGainCollector
{
    /// <summary>
    /// Runs the HoneyGain Linux collector.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Runs the collector until the process is stopped.
        /// </summary>
        /// <param name="args">The command-line arguments.</param>
        /// <returns>The process exit code.</returns>
        public static async Task<int> Main(string[] args)
        {
            string baseDirectory = AppContext.BaseDirectory;
            CollectorSettings settings = new JsonSettingsStore(baseDirectory, new CollectorSettings()).Load();

            if (HasHelp(args))
            {
                Console.WriteLine(
                    "Edit collector-settings.json beside the executable, then run the collector. Use Ctrl+C to stop it.");
                return 0;
            }

            if (!settings.HasCredentials)
            {
                Console.Error.WriteLine(
                    "Configure deviceName, orchestratorUrl, and orchestratorApiKey in collector-settings.json.");
                return 2;
            }

            using CancellationTokenSource cancellation = new();

            Console.CancelKeyPress += (sender, eventArguments) =>
            {
                eventArguments.Cancel = true;
                cancellation.Cancel();
            };

            using PosixSignalRegistration termination = PosixSignalRegistration.Create(
                PosixSignal.SIGTERM,
                context =>
                {
                    context.Cancel = true;
                    cancellation.Cancel();
                });

            try
            {
                using LinuxCollectorRuntime runtime = new(baseDirectory, settings);
                await runtime.RunContinuouslyAsync(cancellation.Token).ConfigureAwait(false);

                return 0;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(string.Concat("The collector failed: ", exception.Message));
                return 1;
            }
        }

        private static bool HasHelp(string[] args)
        {
            foreach (string argument in args)
            {
                if (string.Equals(argument, "--help", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(argument, "-h", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
