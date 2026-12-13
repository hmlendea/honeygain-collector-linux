using System;
using System.IO;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    internal sealed class SourceFile
    {
        internal SourceFile(string repositoryRoot, string absolutePath)
        {
            AbsolutePath = absolutePath;
            RelativePath = Path.GetRelativePath(repositoryRoot, absolutePath);
            FileName = Path.GetFileNameWithoutExtension(absolutePath);
            DirectoryPath = GetParentDirectory(RelativePath);
            Text = File.ReadAllText(absolutePath);
            SyntaxTree = CSharpSyntaxTree.ParseText(Text, path: RelativePath);
            Root = SyntaxTree.GetCompilationUnitRoot();
        }

        internal string AbsolutePath { get; }

        internal string RelativePath { get; }

        internal string FileName { get; }

        internal string DirectoryPath { get; }

        internal string Text { get; }

        internal SyntaxTree SyntaxTree { get; }

        internal CompilationUnitSyntax Root { get; }

        private static string GetParentDirectory(string relativePath)
        {
            string? parentDirectory = Path.GetDirectoryName(relativePath);

            if (parentDirectory is null)
            {
                return string.Empty;
            }

            return parentDirectory;
        }
    }
}
