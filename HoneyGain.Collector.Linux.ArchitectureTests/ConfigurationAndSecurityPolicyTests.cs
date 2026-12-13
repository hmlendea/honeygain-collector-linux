using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class ConfigurationAndSecurityPolicyTests
    {
        [Test]
        public void GivenConfigurationJson_WhenInspected_ThenKeysUseCamelCase()
        {
            string configurationPath = Path.Combine(SourceRepository.RepositoryRoot, "HoneyGain.Collector.Linux", "appsettings.json");
            string configuration = File.ReadAllText(configurationPath);
            MatchCollection keys = Regex.Matches(configuration, "\\\"(?<key>[A-Za-z][A-Za-z0-9]*)\\\"\\s*:", RegexOptions.CultureInvariant);

            Assert.That(keys, Is.Not.Empty);

            foreach (Match key in keys)
            {
                Assert.That(key.Groups["key"].Value[0], Is.Not.EqualTo(char.ToUpperInvariant(key.Groups["key"].Value[0])));
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenSensitiveLiteralAssignmentsAreAbsent()
        {
            Regex secretAssignment = new(
                "(?i)(password|passwd|pwd|secret|token|api[_-]?key|client[_-]?secret|connection[_-]?string)\\s*[:=]\\s*\\\"[^\\\"]{8,}\\\"",
                RegexOptions.CultureInvariant);

            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.That(secretAssignment.IsMatch(source.Text), Is.False, source.RelativePath);
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenInsecureTlsAndCertificateBypassAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Text.Contains("DangerousAcceptAnyServerCertificateValidator", StringComparison.Ordinal), Is.False, source.RelativePath);
                    Assert.That(source.Text.Contains("InsecureSkipVerify", StringComparison.Ordinal), Is.False, source.RelativePath);
                    Assert.That(source.Text.Contains("Ssl3", StringComparison.Ordinal), Is.False, source.RelativePath);
                    Assert.That(source.Text.Contains("Tls11", StringComparison.Ordinal), Is.False, source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenProductionSources_WhenInspected_ThenNoUserInputIsPassedToProcessLaunchByName()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in source.Root.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    string expression = invocation.Expression.ToString();

                    if (expression.EndsWith("Process.Start", StringComparison.Ordinal) || expression.EndsWith("ProcessStartInfo", StringComparison.Ordinal))
                    {
                        Assert.That(invocation.ArgumentList.Arguments.Any(argument => argument.Expression is IdentifierNameSyntax), Is.False, source.RelativePath);
                    }
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenInspected_ThenFilesystemPathsDoNotUseTemporaryDirectories()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Text.Contains("/tmp", StringComparison.Ordinal), Is.False, source.RelativePath);
                    Assert.That(source.Text.Contains("/var/tmp", StringComparison.Ordinal), Is.False, source.RelativePath);
                    Assert.That(source.Text.Contains("0777", StringComparison.Ordinal), Is.False, source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenProductionSources_WhenInspected_ThenSensitiveLoggingNamesAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                Assert.That(
                    source.Root.DescendantNodes().OfType<InvocationExpressionSyntax>().Any(invocation => invocation.Expression.ToString().Contains("Log", StringComparison.Ordinal) && invocation.ArgumentList.ToString().Contains("apiKey", StringComparison.OrdinalIgnoreCase)),
                    Is.False,
                    source.RelativePath);
            }
        }
    }
}
