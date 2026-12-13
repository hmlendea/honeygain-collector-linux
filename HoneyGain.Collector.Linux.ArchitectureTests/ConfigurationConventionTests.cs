using System;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class ConfigurationConventionTests
    {
        [Test]
        public void GivenConfigurationBindings_WhenInspected_ThenSectionNamesAreReferencedThroughSectionName()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in source.Root.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    if (!invocation.Expression.ToString().EndsWith("GetSection", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    Assert.That(
                        invocation.ArgumentList.Arguments.ToString(),
                        Does.Contain("SectionName").Or.Contain("nameof"),
                        source.RelativePath);
                }
            }
        }

        [Test]
        public void GivenConfigurationSources_WhenInspected_ThenMachineSpecificPathsAreAbsent()
        {
            Regex machinePath = new(
                @"(?:/home/|/Users/|[A-Za-z]:[\\/]+Users[\\/]+|[A-Za-z]:[\\/]+Windows)",
                RegexOptions.CultureInvariant);

            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                Assert.That(machinePath.IsMatch(source.Text), Is.False, source.RelativePath);
            }
        }

        [Test]
        public void GivenPublicProductionTypes_WhenInspected_ThenTheyHaveDocumentation()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                foreach (BaseTypeDeclarationSyntax declaration in source.Root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    if (!declaration.Modifiers.Any(modifier => modifier.ValueText == "public"))
                    {
                        continue;
                    }

                    Assert.That(
                        declaration.GetLeadingTrivia().ToFullString().Contains("<summary>", StringComparison.Ordinal),
                        Is.True,
                        $"Public type '{declaration.Identifier.ValueText}' in '{source.RelativePath}' must have XML documentation.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenInspected_ThenDateTimeParsingUsesExplicitFormats()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                foreach (InvocationExpressionSyntax invocation in source.Root.DescendantNodes().OfType<InvocationExpressionSyntax>())
                {
                    string expression = invocation.Expression.ToString();

                    if (expression.EndsWith("DateTime.Parse", StringComparison.Ordinal) || expression.EndsWith("DateTime.TryParse", StringComparison.Ordinal))
                    {
                        Assert.That(invocation.ArgumentList.Arguments.Count, Is.GreaterThanOrEqualTo(2), source.RelativePath);
                    }
                }
            }
        }
    }
}
