using System;
using System.Linq;
using System.Reflection;

using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

using Assembly = System.Reflection.Assembly;
using Type = System.Type;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    internal static class ArchitectureFixture
    {
        internal static readonly Assembly ProductionAssembly = typeof(Program).Assembly;

        internal static readonly Architecture Architecture = new ArchLoader()
            .LoadAssemblies(ProductionAssembly)
            .Build();

        internal static readonly Type[] ProductionTypes = ProductionAssembly
            .GetTypes()
            .Where(type => type.Namespace is not null)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToArray();
    }
}
