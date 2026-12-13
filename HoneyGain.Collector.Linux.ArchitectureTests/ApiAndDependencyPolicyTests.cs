using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class ApiAndDependencyPolicyTests
    {
        [Test]
        public void GivenProductionAssembly_WhenInspected_ThenOnlyExpectedExternalPackagesAreReferenced()
        {
            HashSet<string> allowedPrefixes = new(StringComparer.Ordinal)
            {
                "HoneyGain.ImageRuntime",
                "HoneyGain.Orchestrator.Client",
                "Microsoft.Extensions",
                "NuciLog",
                "NuciWeb",
                "System",
            };
            string[] references = ArchitectureFixture.ProductionAssembly
                .GetReferencedAssemblies()
                .Select(GetAssemblyName)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();

            Assert.That(references, Is.Not.Empty);
            Assert.That(
                references.All(reference => allowedPrefixes.Any(prefix => reference.StartsWith(prefix, StringComparison.Ordinal))),
                Is.True);
        }

        [Test]
        public void GivenProductionAssembly_WhenInspected_ThenNoTestAssembliesAreReferenced()
        {
            string[] references = ArchitectureFixture.ProductionAssembly
                .GetReferencedAssemblies()
                .Select(GetAssemblyName)
                .ToArray();

            Assert.That(references.Any(reference => reference.Contains("Test", StringComparison.Ordinal)), Is.False);
        }

        private static string GetAssemblyName(AssemblyName reference)
        {
            string? name = reference.Name;

            if (name is null)
            {
                return string.Empty;
            }

            return name;
        }

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenPublicTypesHaveNoTestVisibility()
        {
            Type[] publicTypes = ArchitectureFixture.ProductionTypes
                .Where(type => type.IsPublic)
                .ToArray();

            Assert.That(publicTypes, Is.Not.Empty);
            Assert.That(publicTypes.All(type => !type.Name.Contains("Test", StringComparison.Ordinal)), Is.True);
        }

        [Test]
        public void GivenProductionMethods_WhenInspected_ThenMethodsHaveAtMostSevenParameters()
        {
            MethodInfo[] methods = ArchitectureFixture.ProductionTypes
                .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                .ToArray();

            Assert.That(methods, Is.Not.Empty);
            Assert.That(methods.All(method => method.GetParameters().Length <= 7), Is.True);
        }

        [Test]
        public void GivenProductionMethods_WhenInspected_ThenCancellationTokensAreLastWhenPresent()
        {
            foreach (MethodInfo method in ArchitectureFixture.ProductionTypes
                .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)))
            {
                ParameterInfo[] parameters = method.GetParameters();
                int cancellationIndex = Array.FindIndex(parameters, parameter => parameter.ParameterType == typeof(System.Threading.CancellationToken));

                if (cancellationIndex >= 0)
                {
                    Assert.That(cancellationIndex, Is.EqualTo(parameters.Length - 1), method.Name);
                }
            }
        }
    }
}
