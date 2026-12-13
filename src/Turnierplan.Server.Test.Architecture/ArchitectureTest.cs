using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Turnierplan.Server.Test.Architecture;

public class ArchitectureTest
{
    private static readonly ArchUnitNET.Domain.Architecture __architecture = new ArchLoader().LoadAssemblies(
        System.Reflection.Assembly.Load("Turnierplan.Server")
    ).Build();

    [Fact]
    public void All_Types_Except_Migrations_And_Nested_Types_Should_Be_Internal()
    {
        var rule = Types()
            .That()
            .ResideInNamespaceOrBelow("Turnierplan.Server")
            .And()
            .DoNotResideInNamespaceOrBelow("Turnierplan.Server.Migrations")
            .And()
            .AreNotNested()
            .Should()
            .BeInternal();

        rule.Check(__architecture);
    }
}
