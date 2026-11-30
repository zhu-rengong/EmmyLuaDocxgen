using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;

namespace EmmyLuaDocxgen.Tests;

public sealed class AssemblyLoaderTests
{
    [Fact]
    public void LoadsAllTypesWithStarFilter()
    {
        using AssemblySet result = Load(CreateSpecs("*"));

        LoadedAssembly example = Assert.Single(result.Assemblies);
        Assert.Equal("Example", example.Name);
        Assert.Contains(example.Types, type => type.FullName == "Example.Core.Entity");
        Assert.Contains(example.Types, type => type.FullName == "Example.Core.Entity+Metadata");
        Assert.Contains(example.Types, type => type.FullName == "GlobalEntity");
        Assert.Contains(example.Types, type => type.FullName == "Example.Types.Box`1");
    }

    [Fact]
    public void LoadsTypesByNamespaceWildcard()
    {
        using AssemblySet result = Load(CreateSpecs("Example.Core.*"));
        LoadedAssembly example = Assert.Single(result.Assemblies);

        Assert.Contains(example.Types, type => type.FullName == "Example.Core.Entity");
        Assert.Contains(example.Types, type => type.FullName == "Example.Core.Entity+Metadata");
        Assert.DoesNotContain(example.Types, type => type.FullName == "Example.Battle.BattleEntity");
    }

    [Fact]
    public void LoadsTypeByExactName()
    {
        using AssemblySet result = Load(CreateSpecs("Example.Core.IEntity"));
        LoadedAssembly example = Assert.Single(result.Assemblies);
        Type type = Assert.Single(example.Types);

        Assert.Equal("Example.Core.IEntity", type.FullName);
    }

    [Fact]
    public void LoadsRuntimeAssemblyByPrefix()
    {
        using AssemblySet result = Load(
        [
            new AssemblySpec("runtime:System.Private.CoreLib.dll", ["System.DateTime"], null)
        ]);

        LoadedAssembly runtime = Assert.Single(result.Assemblies);
        Type type = Assert.Single(runtime.Types);

        Assert.Equal("System.DateTime", type.FullName);
    }

    [Fact]
    public void ReportsUnusedTypeFilters()
    {
        var logger = new TestLogger<AssemblyLoader>();
        using AssemblySet result = new AssemblyLoader(logger).Load(
            new GenerationPlan(
                [new AssemblySpec(TestPaths.ExampleAssembly, ["Example.Core.DoesNotExist"], null)],
                true,
                Path.GetTempPath(),
                "test",
                []),
            Path.GetTempPath());

        Assert.Empty(result.Assemblies[0].Types);
        Assert.Contains(logger.Entries, entry => entry.Message.Contains("Unused type filter", StringComparison.Ordinal));
    }

    [Fact]
    public void SkipsMissingAssemblyAndContinues()
    {
        var logger = new TestLogger<AssemblyLoader>();
        string missing = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");

        using AssemblySet result = new AssemblyLoader(logger).Load(
            new GenerationPlan(
                [
                    new AssemblySpec(missing, ["*"], null),
                    new AssemblySpec(TestPaths.ExampleAssembly, ["Example.Core.IEntity"], null)
                ],
                true,
                Path.GetTempPath(),
                "test",
                []),
            Path.GetTempPath());

        Assert.Single(result.Assemblies);
        Assert.Contains(logger.Entries, entry => entry.Message.Contains("not found", StringComparison.Ordinal));
    }

    private static AssemblySet Load(IReadOnlyList<AssemblySpec> specs) =>
        new AssemblyLoader(new TestLogger<AssemblyLoader>()).Load(
            new GenerationPlan(specs, true, Path.GetTempPath(), "test", []),
            Path.GetTempPath());

    private static IReadOnlyList<AssemblySpec> CreateSpecs(params string[] types) =>
    [
        new AssemblySpec(TestPaths.ExampleAssembly, types, null)
    ];
}
