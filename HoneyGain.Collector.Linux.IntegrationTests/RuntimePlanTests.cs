using System;
using System.IO;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    [TestFixture]
    public sealed class RuntimePlanTests
    {
        [TestCase("arm", "linux-arm")]
        [TestCase("arm64", "linux-arm64")]
        [TestCase("amd64", "linux-amd64")]
        public void GivenSupportedArchitecture_WhenConverted_ThenTheLinuxPlatformLabelIsCreated(
            string architecture,
            string expectedLabel)
        {
            RuntimePlatform platform = RuntimePlatform.FromArchitecture(architecture);

            Assert.Multiple(() =>
            {
                Assert.That(platform.Architecture, Is.EqualTo(architecture));
                Assert.That(platform.CreateLabel(), Is.EqualTo(expectedLabel));
            });
        }

        [Test]
        public void GivenAnExtractedRuntime_WhenBuilt_ThenItsEntrypointIsRecorded()
        {
            string root = BuildRuntimeRoot();
            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(root);

            Assert.Multiple(() =>
            {
                Assert.That(plan.RuntimeRoot, Is.EqualTo(Path.Combine(root, "rootfs")));
                Assert.That(plan.Arguments, Is.Not.Null);
                Assert.That(plan.EnvironmentVariables, Is.Not.Null);
            });
        }

        [Test]
        public void GivenAccountSettings_WhenCredentialsAreApplied_ThenThePlanContainsExpectedEnvironmentVariables()
        {
            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(BuildRuntimeRoot());
            ImageRuntimeSettings settings = new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
            };

            RuntimePlanBuilder.ApplyCredentials(plan, settings.EmailAddress, settings.Password, settings.DeviceName);

            Assert.Multiple(() =>
            {
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("Angetenar"));
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("testy@example.com"));
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("example-password"));
            });
        }

        [Test]
        public void GivenRuntimePlan_WhenProcessRequestIsBuilt_ThenExecutableAndWorkingDirectoryAreAbsolute()
        {
            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(BuildRuntimeRoot());

            var request = RuntimePlanBuilder.BuildProcessRequest(plan);

            Assert.Multiple(() =>
            {
                Assert.That(Path.IsPathFullyQualified(request.ExecutablePath), Is.True);
                Assert.That(Path.IsPathFullyQualified(request.WorkingDirectory), Is.True);
                Assert.That(request.Arguments, Is.Not.Null);
            });
        }

        private static string BuildRuntimeRoot()
        {
            string root = Path.Combine(Path.GetTempPath(), "honeygain-runtime", Guid.NewGuid().ToString("N"));
            string runtimeRoot = Path.Combine(root, "rootfs");
            Directory.CreateDirectory(Path.Combine(runtimeRoot, "app"));
            File.WriteAllText(Path.Combine(runtimeRoot, "app", "honeygain"), "#!/bin/sh\n");

            return root;
        }
    }
}
