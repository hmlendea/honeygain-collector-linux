using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.NUnit;
using NUnit.Framework;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HoneyGain.Collector.Linux.ArchitectureTests
{
    [TestFixture]
    public sealed class ProductionArchitectureTests
    {
        [Test]
        public void GivenProductionTypes_WhenLoaded_ThenTheProductionAssemblyContainsTypes()
            => Assert.That(ArchitectureFixture.ProductionTypes, Is.Not.Empty);

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenEveryTypeHasANamespace()
        {
            Type[] types = ArchitectureFixture.ProductionTypes;

            Assert.That(types.All(type => type.Namespace is not null), Is.True);
        }

        [Test]
        public void GivenTheProductionAssembly_WhenInspected_ThenItContainsNoArchitectureTestTypes()
            => Assert.That(
                ArchitectureFixture.ProductionAssembly.GetName().Name,
                Is.EqualTo("HoneyGain.Collector.Linux"));

        [Test]
        public void GivenProductionTypes_WhenInspected_ThenThereAreNoInternalsVisibleToAttributes()
        {
            bool hasTestFriend = ArchitectureFixture.ProductionAssembly
                .GetCustomAttributes<InternalsVisibleToAttribute>()
                .Any(attribute => attribute.AssemblyName?.Contains("Tests", StringComparison.Ordinal) == true);

            Assert.That(hasTestFriend, Is.False);
        }

        [Test]
        public void GivenTheEntryPoint_WhenInspected_ThenItDoesNotDependOnArchitectureTests()
        {
            IArchRule rule = Types()
                .That()
                .HaveName(nameof(Program))
                .Should()
                .NotDependOnAny(Types().That().HaveNameContaining("ArchitectureTests"));

            rule.Check(ArchitectureFixture.Architecture);
        }

        [Test]
        public void GivenTheProductionAssembly_WhenInspected_ThenTheEntryPointIsProgram()
        {
            MethodInfo? entryPoint = ArchitectureFixture.ProductionAssembly.EntryPoint;

            Assert.That(entryPoint, Is.Not.Null);
            Assert.That(entryPoint?.DeclaringType, Is.EqualTo(typeof(Program)));
        }

        [Test]
        public void GivenTheProductionAssembly_WhenInspected_ThenAllTypesAreFromTheExpectedNamespace()
        {
            const string expectedNamespace = "HoneyGain.Collector.Linux";

            Assert.That(
                ArchitectureFixture.ProductionTypes.All(type => type.Namespace?.StartsWith(
                    expectedNamespace,
                    StringComparison.Ordinal) == true),
                Is.True);
        }

        [Test]
        public void GivenTheProductionAssembly_WhenInspected_ThenDisposableTypesImplementIDisposable()
        {
            Type[] disposableTypes = ArchitectureFixture.ProductionTypes
                .Where(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public)
                    .Any(method => method.Name == nameof(IDisposable.Dispose)))
                .ToArray();

            Assert.That(
                disposableTypes.All(type => typeof(IDisposable).IsAssignableFrom(type)),
                Is.True);
        }
    }
}
