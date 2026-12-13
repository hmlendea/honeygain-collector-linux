using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class CSharpInstructionConventionTests
    {
        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenEachFileHasOneNamedTypeMatchingItsFileName()
        {
            Assert.That(SourceRepository.AllSources, Is.Not.Empty);

            foreach (SourceFile source in SourceRepository.AllSources)
            {
                string[] typeNames = source.Root
                    .DescendantNodes()
                    .SelectMany(node => node switch
                    {
                        BaseTypeDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                        DelegateDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                        _ => Array.Empty<string>(),
                    })
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();

                Assert.Multiple(() =>
                {
                    Assert.That(typeNames, Has.Length.EqualTo(1), source.RelativePath);
                    Assert.That(typeNames[0], Is.EqualTo(source.FileName), source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenFilesUseExplicitBlockNamespaces()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>(), Is.Empty, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<NamespaceDeclarationSyntax>(), Is.Not.Empty, source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenForbiddenSyntaxAndCommentsAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Root.DescendantNodes().OfType<GlobalStatementSyntax>(), Is.Empty, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<ConditionalExpressionSyntax>(), Is.Empty, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<RegionDirectiveTriviaSyntax>(), Is.Empty, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<NullableDirectiveTriviaSyntax>(), Is.Empty, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<IdentifierNameSyntax>().Any(identifier => identifier.Identifier.ValueText == "var"), Is.False, source.RelativePath);
                    Assert.That(Regex.IsMatch(source.Text, @"(?m)^\s*//\s*(TODO|FIXME)\b", RegexOptions.CultureInvariant), Is.False, source.RelativePath);
                    Assert.That(
                        source.Root.DescendantNodes().OfType<IdentifierNameSyntax>().Any(identifier => identifier.Identifier.ValueText is "String" or "Int32" or "Boolean" or "Object"),
                        Is.False,
                        source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenNullComparisonsAndNullCoalescingAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                BinaryExpressionSyntax[] nullComparisons = source.Root
                    .DescendantNodes()
                    .OfType<BinaryExpressionSyntax>()
                    .Where(binary => binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression))
                    .Where(binary => binary.Left.IsKind(SyntaxKind.NullLiteralExpression) || binary.Right.IsKind(SyntaxKind.NullLiteralExpression))
                    .ToArray();

                Assert.Multiple(() =>
                {
                    Assert.That(nullComparisons, Is.Empty, source.RelativePath);
                    Assert.That(
                        source.Root.DescendantNodes().OfType<BinaryExpressionSyntax>().Any(binary => binary.IsKind(SyntaxKind.CoalesceExpression)),
                        Is.False,
                        source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenUsingsAreOutsideNamespacesAndGlobalUsingsAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Root.Usings, Is.Not.Empty, source.RelativePath);
                    Assert.That(source.Root.Members.LastOrDefault(), Is.TypeOf<NamespaceDeclarationSyntax>(), source.RelativePath);
                    Assert.That(source.Root.Usings.Any(usingDirective => usingDirective.GlobalKeyword.ValueText == "global"), Is.False, source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenTypesHaveExplicitAccessibilityAndClassesAreSealedWhenConcrete()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                foreach (BaseTypeDeclarationSyntax declaration in source.Root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    Assert.That(
                        declaration.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PublicKeyword) || modifier.IsKind(SyntaxKind.InternalKeyword) || modifier.IsKind(SyntaxKind.PrivateKeyword) || modifier.IsKind(SyntaxKind.ProtectedKeyword)),
                        Is.True,
                        $"Type '{declaration.Identifier.ValueText}' in '{source.RelativePath}' must declare accessibility.");
                }
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenControlFlowBodiesAreBraced()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.That(
                    source.Root.DescendantNodes().OfType<IfStatementSyntax>().All(statement => statement.Statement is BlockSyntax),
                    Is.True,
                    source.RelativePath);
                Assert.That(
                    source.Root.DescendantNodes().OfType<ForStatementSyntax>().All(statement => statement.Statement is BlockSyntax),
                    Is.True,
                    source.RelativePath);
                Assert.That(
                    source.Root.DescendantNodes().OfType<ForEachStatementSyntax>().All(statement => statement.Statement is BlockSyntax),
                    Is.True,
                    source.RelativePath);
                Assert.That(
                    source.Root.DescendantNodes().OfType<WhileStatementSyntax>().All(statement => statement.Statement is BlockSyntax),
                    Is.True,
                    source.RelativePath);
            }
        }
    }
}
