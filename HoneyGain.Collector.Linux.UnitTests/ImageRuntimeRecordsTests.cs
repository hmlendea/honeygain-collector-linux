using System;

using HoneyGain.ImageRuntime.Registry;
using HoneyGain.ImageRuntime.Service;
using HoneyGain.ImageRuntime.Storage;

using HoneyGain.Orchestrator.Client.Service;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.UnitTests
{
    [TestFixture]
    public sealed class ImageRuntimeRecordsTests
    {
        [Test]
        public static void GivenEquivalentManifestRecords_WhenCompared_ThenTheyAreEqual()
        {
            ResolvedImageManifest first = new("latest", "sha256:abc", "payload", true);
            ResolvedImageManifest second = new("latest", "sha256:abc", "payload", true);

            Assert.Multiple(() =>
            {
                Assert.That(first, Is.EqualTo(second));
                Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
                Assert.That(first.ToString(), Does.Contain("sha256:abc"));
            });
        }

        [Test]
        public static void GivenAccountCredentials_WhenCreated_ThenBothCredentialsArePreserved()
        {
            AccountCredentials credentials = new("testy@example.com", "example-password");

            Assert.Multiple(() =>
            {
                Assert.That(credentials.EmailAddress, Is.EqualTo("testy@example.com"));
                Assert.That(credentials.Password, Is.EqualTo("example-password"));
            });
        }

        [Test]
        public static void GivenAnImageReport_WhenCreated_ThenItsExecutionStateIsPreserved()
        {
            ImageRunReport report = new("sha256:abc", true, 42, "The image is running.", null);

            Assert.Multiple(() =>
            {
                Assert.That(report.ImageDigest, Is.EqualTo("sha256:abc"));
                Assert.That(report.IsUpdate, Is.True);
                Assert.That(report.ExtractedBytes, Is.EqualTo(42));
                Assert.That(report.Execution, Is.Null);
            });
        }

        [Test]
        public static void GivenLocalImageMetadata_WhenCreated_ThenItsLifecycleFlagsArePreserved()
        {
            LocalImage image = new("linux-amd64-sha256:abc", "sha256:abc", true, true, 873);

            Assert.Multiple(() =>
            {
                Assert.That(image.Label, Is.EqualTo("linux-amd64-sha256:abc"));
                Assert.That(image.Digest, Is.EqualTo("sha256:abc"));
                Assert.That(image.IsComplete, Is.True);
                Assert.That(image.IsActive, Is.True);
                Assert.That(image.SizeInBytes, Is.EqualTo(873));
            });
        }
    }
}
