using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class ProgramTests
    {
        [Test]
        public async Task GivenHelpArgument_WhenTheExecutableRuns_ThenItPrintsUsageAndReturnsSuccess()
        {
            ProcessStartInfo startInfo = new(BuildExecutablePath(), "--help")
            {
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
            };

            using Process process = Process.Start(startInfo)!;
            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            Assert.Multiple(() =>
            {
                Assert.That(process.ExitCode, Is.EqualTo(0));
                Assert.That(output, Does.Contain("appsettings.json"));
                Assert.That(error, Is.Empty);
            });
        }

        private static string BuildExecutablePath()
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "HoneyGain.Collector.Linux");

            Assert.That(File.Exists(path), Is.True, "The production executable was not built.");
            return path;
        }
    }
}
