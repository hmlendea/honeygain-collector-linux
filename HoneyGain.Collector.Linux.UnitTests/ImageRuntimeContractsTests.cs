using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using HoneyGain.ImageRuntime.Configuration;
using HoneyGain.ImageRuntime.Registry;
using HoneyGain.ImageRuntime.Runtime;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class ImageRuntimeContractsTests
    {
        [TestCase("arm", "arm", "linux-arm")]
        [TestCase("arm64-v8a", "arm64", "linux-arm64")]
        [TestCase("x86_64", "amd64", "linux-amd64")]
        [TestCase("amd64", "amd64", "linux-amd64")]
        public static void GivenAnArchitecture_WhenAPlatformIsCreated_ThenItUsesTheCanonicalLabel(
            string architecture,
            string expectedArchitecture,
            string expectedLabel)
            => Assert.Multiple(() =>
            {
                RuntimePlatform platform = RuntimePlatform.FromArchitecture(architecture);

                Assert.That(platform.Architecture, Is.EqualTo(expectedArchitecture));
                Assert.That(platform.CreateLabel(), Is.EqualTo(expectedLabel));
            });

        [Test]
        public static void GivenAnUnknownArchitecture_WhenAPlatformIsCreated_ThenItIsRejected()
            => Assert.That(
                () => RuntimePlatform.FromArchitecture("mips"),
                Throws.TypeOf<ArgumentOutOfRangeException>());

        [TestCase("application/vnd.docker.image.rootfs.diff.tar.gzip", true, false)]
        [TestCase("application/vnd.docker.image.rootfs.diff.tar", false, true)]
        [TestCase("application/octet-stream", false, false)]
        public static void GivenALayerMediaType_WhenItIsClassified_ThenItsCompressionIsIdentified(
            string mediaType,
            bool expectedGzip,
            bool expectedTar)
            => Assert.Multiple(() =>
            {
                Assert.That(LayerMediaTypeExtensions.IsGzipCompressed(mediaType), Is.EqualTo(expectedGzip));
                Assert.That(LayerMediaTypeExtensions.IsUncompressedTar(mediaType), Is.EqualTo(expectedTar));
            });

        [Test]
        public static void GivenRegistrySettings_WhenAddressesAreCreated_ThenAllReferencesAreEscapedAndAbsolute()
        {
            ImageRuntimeSettings settings = new()
            {
                RegistryAuthenticationHost = "auth.example.com",
                RegistryHost = "registry.example.com",
                RegistryServiceName = "registry.example.com",
                ImageRepository = "honeygain/honeygain",
            };

            Assert.Multiple(() =>
            {
                Assert.That(RegistryAddressFactory.CreateTokenAddress(settings).AbsoluteUri,
                    Does.Contain("auth.example.com/token?service=registry.example.com&scope=repository:honeygain/honeygain:pull"));
                Assert.That(RegistryAddressFactory.CreateManifestAddress(settings, "latest").AbsoluteUri,
                    Does.Contain("/v2/honeygain/honeygain/manifests/latest"));
                Assert.That(RegistryAddressFactory.CreateBlobAddress(settings, "sha256:abc").AbsoluteUri,
                    Does.Contain("/v2/honeygain/honeygain/blobs/sha256:abc"));
            });
        }

        [Test]
        public static void GivenDefaultSettings_WhenCredentialsAreChecked_ThenOnlyCompleteCredentialsAreAvailable()
        {
            ImageRuntimeSettings settings = new();

            Assert.That(settings.HasCredentials, Is.False);

            settings.DeviceName = "Angetenar";
            settings.OrchestratorUrl = "https://example.com";
            settings.OrchestratorApiKey = "example-api-key";
            settings.EmailAddress = "testy@example.com";
            settings.Password = "example-password";

            Assert.That(settings.HasCredentials, Is.True);
        }

        [Test]
        public static void GivenAnImageDirectory_WhenTheRuntimePlanIsBuilt_ThenTheEntryPointAndEnvironmentAreAvailable()
        {
            string root = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "rootfs", "app"));
            File.WriteAllText(Path.Combine(root, "rootfs", "app", "honeygain"), "runtime");

            RuntimeLaunchPlan plan = RuntimePlanBuilder.Build(root);
            ImageRuntimeSettings settings = new()
            {
                DeviceName = "Angetenar",
                EmailAddress = "testy@example.com",
                Password = "example-password",
            };

            RuntimePlanBuilder.ApplyCredentials(plan, settings);

            Assert.Multiple(() =>
            {
                Assert.That(plan.RuntimeRoot, Is.EqualTo(Path.Combine(root, "rootfs")));
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("Angetenar"));
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("testy@example.com"));
                Assert.That(plan.EnvironmentVariables.Values, Does.Contain("example-password"));
            });
        }

        [Test]
        public static void GivenAnImageWithoutAnEntrypoint_WhenTheRuntimePlanIsBuilt_ThenItIsRejected()
        {
            string root = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "rootfs"));

            Assert.That(
                () => RuntimePlanBuilder.Build(root),
                Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public static void GivenResolverAddresses_WhenResolverConfigurationIsWritten_ThenAllAddressesAreRecorded()
        {
            string root = Path.Combine(Path.GetTempPath(), "honeygain-unit", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "etc"));

            RuntimePlanBuilder.WriteResolverConfig(root, ["192.0.2.1", "2001:db8::1"]);

            Assert.That(
                File.ReadAllLines(Path.Combine(root, "etc", "resolv.conf")),
                Is.EqualTo(["nameserver 192.0.2.1", "nameserver 2001:db8::1"]));
        }
    }
}
