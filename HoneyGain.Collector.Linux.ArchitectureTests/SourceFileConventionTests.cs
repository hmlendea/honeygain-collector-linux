using System;
using System.Linq;

using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class SourceFileConventionTests
    {
        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenDeclaredTypesMatchFileNames()
        {
            Assert.That(SourceRepository.AllSources, Is.Not.Empty);

            foreach (SourceFile source in SourceRepository.AllSources)
            {
                string[] declaredTypes = GetDeclaredTypeNames(source);

                Assert.Multiple(() =>
                {
                    Assert.That(declaredTypes, Has.Length.EqualTo(1), source.RelativePath);
                    Assert.That(declaredTypes[0], Is.EqualTo(source.FileName), source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenUnexpectedPartialDeclarationsAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                if (source.FileName == "Program")
                {
                    continue;
                }

                Assert.That(
                    source.Root.DescendantNodes().OfType<TypeDeclarationSyntax>()
                        .Any(declaration => declaration.Modifiers.Any(modifier => modifier.ValueText == "partial")),
                    Is.False,
                    source.RelativePath);
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenNoFileIsEmpty()
            => Assert.That(SourceRepository.AllSources.All(source => source.Text.Length > 0), Is.True);

        private static string[] GetDeclaredTypeNames(SourceFile source)
            => source.Root
                .DescendantNodes()
                .SelectMany(node => node switch
                {
                    BaseTypeDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                    DelegateDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                    _ => Array.Empty<string>(),
                })
                .Distinct(StringComparer.Ordinal)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();
    }
}
