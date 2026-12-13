using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class ProjectAndSourcePolicyTests
    {
        [Test]
        public void GivenTheProductionProject_WhenInspected_ThenRequiredCSharpPropertiesAreEnabled()
        {
            XDocument project = LoadProject("HoneyGain.Collector.Linux");
            Dictionary<string, string> properties = ReadProperties(project);

            Assert.Multiple(() =>
            {
                Assert.That(properties["TargetFramework"], Is.EqualTo("net10.0"));
                Assert.That(properties["ImplicitUsings"], Is.EqualTo("disable"));
                Assert.That(properties["LangVersion"], Is.EqualTo("latest"));
                Assert.That(properties["Nullable"], Is.EqualTo("enable"));
                Assert.That(properties["IsPackable"], Is.EqualTo("false"));
            });
        }

        [Test]
        public void GivenTheArchitectureProject_WhenInspected_ThenItIsAnExcludedNonPackableTestProject()
        {
            XDocument project = LoadProject("HoneyGain.Collector.Linux.ArchitectureTests");
            Dictionary<string, string> properties = ReadProperties(project);

            Assert.Multiple(() =>
            {
                Assert.That(properties["IsTestProject"], Is.EqualTo("true"));
                Assert.That(properties["ExcludeFromCodeCoverage"], Is.EqualTo("true"));
                Assert.That(properties["IsPackable"], Is.EqualTo("false"));
            });
        }

        [Test]
        public void GivenTheIntegrationProject_WhenInspected_ThenItIsAnExcludedNonPackableTestProject()
        {
            XDocument project = LoadProject("HoneyGain.Collector.Linux.IntegrationTests");
            Dictionary<string, string> properties = ReadProperties(project);

            Assert.Multiple(() =>
            {
                Assert.That(properties["IsTestProject"], Is.EqualTo("true"));
                Assert.That(properties["ExcludeFromCodeCoverage"], Is.EqualTo("true"));
                Assert.That(properties["IsPackable"], Is.EqualTo("false"));
            });
        }

        [Test]
        public void GivenTheProductionProject_WhenInspected_ThenPackageReferencesAreAlphabetical()
        {
            XDocument project = LoadProject("HoneyGain.Collector.Linux");
            string[] packages = project
                .Descendants("PackageReference")
                .Select(GetPackageName)
                .ToArray();

            Assert.That(packages, Is.Not.Empty);
            Assert.That(packages, Is.EqualTo(packages.OrderBy(package => package, StringComparer.Ordinal)));
        }

        [Test]
        public void GivenTheSolution_WhenInspected_ThenTheProductionProjectPrecedesTheArchitectureProject()
        {
            string solutionPath = Path.Combine(SourceRepository.RepositoryRoot, "HoneyGain.Collector.Linux.slnx");
            string solution = File.ReadAllText(solutionPath);

            Assert.That(solution.IndexOf("HoneyGain.Collector.Linux.csproj", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
            Assert.That(solution.IndexOf("HoneyGain.Collector.Linux.ArchitectureTests.csproj", StringComparison.Ordinal), Is.GreaterThanOrEqualTo(0));
            Assert.That(
                solution.IndexOf("HoneyGain.Collector.Linux.csproj", StringComparison.Ordinal),
                Is.LessThan(solution.IndexOf("HoneyGain.Collector.Linux.ArchitectureTests.csproj", StringComparison.Ordinal)));
        }

        private static XDocument LoadProject(string projectName)
            => XDocument.Load(Path.Combine(SourceRepository.RepositoryRoot, projectName, projectName + ".csproj"));

        private static string GetPackageName(XElement reference)
        {
            XAttribute? include = reference.Attribute("Include");

            if (include is null)
            {
                return string.Empty;
            }

            return include.Value;
        }

        private static Dictionary<string, string> ReadProperties(XDocument project)
            => project
                .Descendants("PropertyGroup")
                .Elements()
                .GroupBy(element => element.Name.LocalName, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Last().Value,
                    StringComparer.Ordinal);
    }
}
