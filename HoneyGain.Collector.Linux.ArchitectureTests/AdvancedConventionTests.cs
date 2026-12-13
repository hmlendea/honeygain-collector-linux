using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class AdvancedConventionTests
    {
        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenParametersAreBoundedAndNonOptional()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                foreach (ParameterSyntax parameter in source.Root.DescendantNodes().OfType<ParameterSyntax>())
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(parameter.Default, Is.Null, source.RelativePath);
                        Assert.That(parameter.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.RefKeyword) || modifier.IsKind(SyntaxKind.OutKeyword)), Is.False, source.RelativePath);
                    });
                }

                Assert.That(
                    source.Root.DescendantNodes().OfType<ParameterListSyntax>().All(parameters => parameters.Parameters.Count <= 7),
                    Is.True,
                    source.RelativePath);
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenInitAccessorsAndTupleTypesAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(source.Root.DescendantNodes().OfType<AccessorDeclarationSyntax>().Any(accessor => accessor.IsKind(SyntaxKind.InitAccessorDeclaration)), Is.False, source.RelativePath);
                    Assert.That(source.Root.DescendantNodes().OfType<TupleTypeSyntax>(), Is.Empty, source.RelativePath);
                });
            }
        }

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenConcreteTypesWithInstanceMethodsHaveColocatedInterfaces()
        {
            foreach (Type type in GetConcreteInstanceTypes())
            {
                bool hasPublicInstanceMethod = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly).Length > 0;

                if (!hasPublicInstanceMethod)
                {
                    continue;
                }

                string interfaceName = "I" + type.Name;
                bool hasInterface = type.Assembly.GetTypes().Any(candidate => candidate.Name == interfaceName && candidate.IsAssignableFrom(type));

                Assert.That(
                    hasInterface,
                    Is.True,
                    $"Type '{type.FullName}' must implement '{interfaceName}' when it exposes public instance methods.");
            }
        }

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenConcreteClassesAreSealed()
        {
            foreach (Type type in GetConcreteInstanceTypes())
            {
                Assert.That(type.IsSealed, Is.True, type.FullName);
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenExceptionRethrowsPreserveTheOriginalStack()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                foreach (CatchClauseSyntax clause in source.Root.DescendantNodes().OfType<CatchClauseSyntax>())
                {
                    Assert.That(
                        clause.Block.DescendantNodes().OfType<ThrowStatementSyntax>().All(statement => statement.Expression is null),
                        Is.True,
                        source.RelativePath);
                }
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenEmptyCatchBlocksAreAbsent()
        {
            foreach (SourceFile source in SourceRepository.AllSources)
            {
                Assert.That(
                    source.Root.DescendantNodes().OfType<CatchClauseSyntax>().All(clause => clause.Block.Statements.Count > 0),
                    Is.True,
                    source.RelativePath);
            }
        }

        [Test]
        public void GivenHandwrittenSources_WhenInspected_ThenBooleanNamesUseApprovedPrefixes()
        {
            string[] approvedPrefixes = ["is", "has", "does", "are", "was", "were"];

            foreach (SourceFile source in SourceRepository.AllSources)
            {
                foreach (VariableDeclaratorSyntax variable in source.Root.DescendantNodes().OfType<VariableDeclaratorSyntax>())
                {
                    if (variable.Parent?.Parent is not VariableDeclarationSyntax declaration || declaration.Type.ToString() != "bool")
                    {
                        continue;
                    }

                    Assert.That(
                        approvedPrefixes.Any(prefix => variable.Identifier.ValueText.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)),
                        Is.True,
                        $"Boolean '{variable.Identifier.ValueText}' in '{source.RelativePath}' must use an approved prefix.");
                }
            }
        }

        [Test]
        public void GivenProductionSources_WhenInspected_ThenNamespacesMatchTheProductionRoot()
        {
            foreach (SourceFile source in SourceRepository.ProductionSources)
            {
                Assert.That(
                    source.Root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().All(namespaceDeclaration => namespaceDeclaration.Name.ToString() == "HoneyGain.Collector.Linux"),
                    Is.True,
                    source.RelativePath);
            }
        }

        private static IEnumerable<Type> GetConcreteInstanceTypes()
            => ArchitectureFixture.ProductionTypes
                .Where(type => type.IsClass && !type.IsAbstract);
    }
}
