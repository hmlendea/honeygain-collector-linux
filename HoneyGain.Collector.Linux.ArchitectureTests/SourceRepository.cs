using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    internal static class SourceRepository
    {
        private static readonly string[] ExcludedDirectoryNames =
        [
            "bin",
            "obj",
            ".git",
            ".work",
            ".vs",
            ".vscode",
        ];

        internal static string RepositoryRoot { get; } = ResolveRepositoryRoot();

        internal static IReadOnlyList<SourceFile> ProductionSources { get; } = LoadSources("HoneyGain.Collector.Linux");

        internal static IReadOnlyList<SourceFile> ArchitectureTestSources { get; } = LoadSources("HoneyGain.Collector.Linux.ArchitectureTests");

        internal static IReadOnlyList<SourceFile> AllSources { get; } = LoadAllProductionAndTestSources();

        private static IReadOnlyList<SourceFile> LoadSources(string projectDirectoryName)
        {
            string directory = Path.Combine(RepositoryRoot, projectDirectoryName);

            if (!Directory.Exists(directory))
            {
                return [];
            }

            return EnumerateSourceFiles(directory)
                .OrderBy(file => file, StringComparer.Ordinal)
                .Select(file => new SourceFile(RepositoryRoot, file))
                .ToArray();
        }

        private static IReadOnlyList<SourceFile> LoadAllProductionAndTestSources()
            => ProductionSources
                .Concat(ArchitectureTestSources)
                .OrderBy(source => source.RelativePath, StringComparer.Ordinal)
                .ToArray();

        private static IEnumerable<string> EnumerateSourceFiles(string root)
        {
            Stack<string> pending = new();
            pending.Push(root);

            while (pending.Count > 0)
            {
                string directory = pending.Pop();

                string[] children = ReadDirectorySafely(directory);

                foreach (string child in children)
                {
                    if (Directory.Exists(child))
                    {
                        if (!ExcludedDirectoryNames.Contains(Path.GetFileName(child), StringComparer.Ordinal))
                        {
                            pending.Push(child);
                        }

                        continue;
                    }

                    if (child.EndsWith(".cs", StringComparison.Ordinal))
                    {
                        yield return child;
                    }
                }
            }
        }

        private static string[] ReadDirectorySafely(string directory)
        {
            try
            {
                return Directory.GetFileSystemEntries(directory);
            }
            catch (UnauthorizedAccessException)
            {
                return [];
            }
            catch (IOException)
            {
                return [];
            }
        }

        private static string ResolveRepositoryRoot()
        {
            string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

            Assert.That(Directory.Exists(root), Is.True, "The repository root is not available to the test process.");
            Assert.That(
                File.Exists(Path.Combine(root, "HoneyGain.Collector.Linux.slnx")),
                Is.True,
                "The solution file is not available to the test process.");

            return root;
        }
    }
}
