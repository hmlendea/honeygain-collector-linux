using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    internal static class SyntaxQueries
    {
        internal static IEnumerable<BaseTypeDeclarationSyntax> GetTypeDeclarations(SourceFile source)
            => source.Root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>();

        internal static IEnumerable<string> GetDeclaredTypeNames(SourceFile source)
            => source.Root
                .DescendantNodes()
                .SelectMany(node => node switch
                {
                    BaseTypeDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                    DelegateDeclarationSyntax declaration => [declaration.Identifier.ValueText],
                    _ => Array.Empty<string>(),
                })
                .Distinct(StringComparer.Ordinal)
                .OrderBy(name => name, StringComparer.Ordinal);

        internal static IEnumerable<MethodDeclarationSyntax> GetMethods(SourceFile source)
            => source.Root.DescendantNodes().OfType<MethodDeclarationSyntax>();

        internal static bool HasModifier(SyntaxTokenList modifiers, SyntaxKind kind)
            => modifiers.Any(modifier => modifier.IsKind(kind));
    }
}
