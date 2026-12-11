using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneyGainCollector.ArchitectureTests
{
    /// <summary>
    /// Verifies project and solution configuration conventions.
    /// </summary>
    [TestFixture]
    public sealed class ProjectConventionTests
    {
        private static IEnumerable<string> ProjectPaths
            => [
                "HoneyGainCollector.Core/HoneyGainCollector.Core.csproj",
                "HoneyGainCollector/HoneyGainCollector.csproj",
                "HoneyGainCollector.Core.UnitTests/HoneyGainCollector.Core.UnitTests.csproj"
            ];

        [TestCaseSource(nameof(ProjectPaths))]
        public void GivenProjects_WhenLoaded_ThenRequiredCompilerPropertiesAreDeclared(string projectPath)
        {
            XDocument project = LoadProject(projectPath);

            Assert.That(GetProperty(project, "TargetFramework"), Does.StartWith("net10.0"), $"{projectPath}: net10.0 is required.");
            Assert.That(GetProperty(project, "ImplicitUsings"), Is.EqualTo("disable"), $"{projectPath}: implicit usings must be disabled.");
            Assert.That(GetProperty(project, "LangVersion"), Is.EqualTo("latest"), $"{projectPath}: latest language version is required.");
            Assert.That(GetProperty(project, "Nullable"), Is.EqualTo("enable"), $"{projectPath}: nullable must be enabled.");
        }

        [TestCase("HoneyGainCollector.Core.IntegrationTests/HoneyGainCollector.Core.IntegrationTests.csproj")]
        public void GivenIntegrationTestProjects_WhenLoaded_ThenTheRequiredIntegrationFlagsAreDeclared(string projectPath)
        {
            XDocument project = LoadProject(projectPath);

            Assert.Multiple(() =>
            {
                Assert.That(GetProperty(project, "IsTestProject"), Is.EqualTo("true"));
                Assert.That(GetProperty(project, "ExcludeFromCodeCoverage"), Is.EqualTo("true"));
                Assert.That(GetProperty(project, "IsPackable"), Is.EqualTo("false"));
            });
        }

        [TestCaseSource(nameof(ProjectPaths))]
        public void GivenProjects_WhenLoaded_ThenPackageReferencesAreAlphabetical(string projectPath)
        {
            string[] packages = LoadProject(projectPath).Descendants("PackageReference")
                .Select(reference => GetAttributeValue(reference, "Include"))
                .ToArray();

            Assert.That(packages, Is.EqualTo(packages.OrderBy(package => package, StringComparer.Ordinal).ToArray()), $"{projectPath}: package references must be alphabetised.");
        }

        [Test]
        public void GivenSolution_WhenLoaded_ThenItUsesTheExpectedSdkStyleProjectOrder()
        {
            XDocument solution = XDocument.Parse(ArchitectureResources.Read(ArchitectureResources.ProjectFilePrefix, "HoneyGainCollector.slnx"));
            string[] paths = solution.Descendants("Project").Select(project => GetAttributeValue(project, "Path").Replace('\\', '/')).ToArray();

            Assert.That(paths, Is.EqualTo([
                "HoneyGainCollector/HoneyGainCollector.csproj",
                "HoneyGainCollector.Core/HoneyGainCollector.Core.csproj",
                "HoneyGainCollector.Core.UnitTests/HoneyGainCollector.Core.UnitTests.csproj",
                "HoneyGainCollector.Core.IntegrationTests/HoneyGainCollector.Core.IntegrationTests.csproj",
                "HoneyGainCollector.ArchitectureTests/HoneyGainCollector.ArchitectureTests.csproj"
            ]));
        }

        [Test]
        public void GivenSolution_WhenLoaded_ThenProjectElementsDeclareOnlyPath()
        {
            XDocument solution = XDocument.Parse(ArchitectureResources.Read(ArchitectureResources.ProjectFilePrefix, "HoneyGainCollector.slnx"));

            foreach (XElement project in solution.Descendants("Project"))
            {
                Assert.That(project.Attributes().Select(attribute => attribute.Name.LocalName), Is.EqualTo(["Path"]));
            }
        }

        private static XDocument LoadProject(string projectPath)
            => XDocument.Parse(ArchitectureResources.Read(ArchitectureResources.ProjectFilePrefix, projectPath));

        private static string GetProperty(XDocument project, string propertyName)
        {
            XElement? element = project.Descendants(propertyName).FirstOrDefault();

            if (element is null)
            {
                return string.Empty;
            }

            return element.Value;
        }

        private static string GetAttributeValue(XElement element, string attributeName)
        {
            XAttribute? attribute = element.Attribute(attributeName);

            if (attribute is null)
            {
                return string.Empty;
            }

            return attribute.Value;
        }
    }
}
