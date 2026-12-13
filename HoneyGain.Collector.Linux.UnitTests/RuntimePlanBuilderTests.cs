using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class RuntimePlanBuilderTests
    {
        [Test]
        public static void GivenCredentials_WhenAppliedToAPlan_ThenArgumentsAndEnvironmentVariablesAreAdded()
        {
            RuntimeLaunchPlan plan = new();
            ImageRuntimeSettings settings = new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
            };

            RuntimePlanBuilder.ApplyCredentials(plan, settings.EmailAddress, settings.Password, settings.DeviceName);

            Assert.Multiple(() =>
            {
                Assert.That(plan.Arguments, Is.EqualTo(new[] { "-tou-accept", "-email", "testy@example.com", "-pass", "example-password", "-device", "Angetenar" }));
                Assert.That(plan.EnvironmentVariables["EMAIL"], Is.EqualTo("testy@example.com"));
                Assert.That(plan.EnvironmentVariables["PASSWORD"], Is.EqualTo("example-password"));
                Assert.That(plan.EnvironmentVariables["DEVICE_NAME"], Is.EqualTo("Angetenar"));
            });
        }

        [Test]
        public static void GivenAnExistingPlan_WhenCredentialsAreAppliedTwice_ThenEachApplicationIsAppended()
        {
            RuntimeLaunchPlan plan = new();
            ImageRuntimeSettings settings = new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
            };

            RuntimePlanBuilder.ApplyCredentials(plan, settings.EmailAddress, settings.Password, settings.DeviceName);
            RuntimePlanBuilder.ApplyCredentials(plan, settings.EmailAddress, settings.Password, settings.DeviceName);

            Assert.That(plan.Arguments, Has.Count.EqualTo(14));
        }

        [Test]
        public static void GivenAPlanWithCredentials_WhenNativeArgumentsAreBuilt_ThenRuntimeArgumentsAreAppended()
        {
            RuntimeLaunchPlan plan = new() { RuntimeRoot = "/runtime/root" };
            plan.Arguments.Add("-device");
            plan.Arguments.Add("Angetenar");

            string[] arguments = RuntimePlanBuilder.BuildProotArguments(plan).ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(arguments.Take(7), Is.EqualTo(new[] { "--rootfs=/runtime/root", "--cwd=/app", "--kill-on-exit", "--link2symlink", "--bind=/dev:/dev", "--bind=/proc:/proc", "--bind=/sys:/sys" }));
                Assert.That(arguments[^3..], Is.EqualTo(new[] { "/app/honeygain", "-device", "Angetenar" }));
            });
        }

        [Test]
        public static void GivenAPlanWithoutEtcDirectory_WhenResolverConfigurationIsWritten_ThenNoFileIsCreated()
        {
            string root = BuildTemporaryDirectory();

            RuntimePlanBuilder.WriteResolverConfig(root, ["192.0.2.1"]);

            Assert.That(File.Exists(Path.Combine(root, "etc", "resolv.conf")), Is.False);
        }

        [Test]
        public static void GivenAPlanWithEtcDirectory_WhenResolverConfigurationIsWritten_ThenLinesAreWrittenWithFinalNewline()
        {
            string root = BuildTemporaryDirectory();
            Directory.CreateDirectory(Path.Combine(root, "etc"));

            RuntimePlanBuilder.WriteResolverConfig(root, ["192.0.2.1", "2001:db8::1"]);

            Assert.That(
                File.ReadAllText(Path.Combine(root, "etc", "resolv.conf")),
                Is.EqualTo($"nameserver 192.0.2.1{Environment.NewLine}nameserver 2001:db8::1{Environment.NewLine}"));
        }

        [Test]
        public static void GivenANativeRuntimeWithAContainedLoader_WhenAProcessRequestIsBuilt_ThenTheLoaderIsUsed()
        {
            string root = BuildTemporaryDirectory();
            Directory.CreateDirectory(Path.Combine(root, "rootfs", "app"));
            Directory.CreateDirectory(Path.Combine(root, "rootfs", "lib"));
            File.WriteAllText(Path.Combine(root, "rootfs", "app", "honeygain"), "runtime");
            File.WriteAllText(Path.Combine(root, "rootfs", "lib", "ld-linux-x86-64.so.2"), "loader");
            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(root);

            HoneyGain.ImageRuntime.Processes.ProcessLaunchRequest request = RuntimePlanBuilder.BuildProcessRequest(plan);

            Assert.Multiple(() =>
            {
                Assert.That(request.ExecutablePath, Does.EndWith("ld-linux-x86-64.so.2"));
                Assert.That(request.Arguments, Does.Contain(Path.Combine(root, "rootfs", "app", "honeygain")));
                Assert.That(request.EnvironmentVariables[RuntimeEnvironmentVariables.LibraryPath], Does.Contain(Path.Combine(root, "rootfs", "lib")));
            });
        }

        private static string BuildTemporaryDirectory()
        {
            string directory = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}
