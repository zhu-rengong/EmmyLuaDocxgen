using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Tests;

public sealed class AssemblyLoaderTests
{
    [Fact]
    public void LoadsAllTypesWithStarFilter()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var loader = new AssemblyLoader(logger);
        var result = loader.LoadAssembly(CreateOptions("*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity");
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity+Metadata");
            Assert.Contains(success.Types, type => type.FullName == "GlobalEntity");
            Assert.DoesNotContain(success.Types, type => type.IsGenericType);
            Assert.Equal("Example", success.AssemblyName);
        }
    }

    [Fact]
    public void LoadsTypesByNamespaceWildcard()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity");
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity+Metadata");
            Assert.DoesNotContain(success.Types, type => type.FullName == "Example.Battle.BattleEntity");
        }
    }

    [Fact]
    public void LoadsTypeByExactName()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.IEntity"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            var type = Assert.Single(success.Types);
            Assert.Equal("Example.Core.IEntity", type.FullName);
        }
    }

    [Fact]
    public void LoadsNestedTypeByFullName()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.Entity+Metadata"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            var type = Assert.Single(success.Types);
            Assert.Equal("Example.Core.Entity+Metadata", type.FullName);
        }
    }

    [Fact]
    public void WarnsAboutDuplicateFilters()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("*", "*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        success.Dispose();

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Removed duplicates!");
    }

    [Fact]
    public void WarnsAboutUnusedFilters()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("Example.DoesNotExist.*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Empty(success.Types);
        }

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Unused type filter:");
    }

    [Fact]
    public void ReturnsNotFoundForMissingAssembly()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(new AssemblyOptions { Path = missingPath, Types = ["*"] });

        Assert.Same(AssemblyLoadResult.NotFound, result);
    }

    [Fact]
    public void ReturnsFailedForInvalidAssembly()
    {
        var invalidPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        File.WriteAllText(invalidPath, "not an assembly");

        try
        {
            var logger = new TestLogger<AssemblyLoader>();
            var result = new AssemblyLoader(logger)
                .LoadAssembly(new AssemblyOptions { Path = invalidPath, Types = ["*"] });

            Assert.Same(AssemblyLoadResult.Failed, result);
            Assert.Contains(logger.Entries, entry => entry.Level == LogLevel.Error);
        }
        finally
        {
            File.Delete(invalidPath);
        }
    }

    private static AssemblyOptions CreateOptions(params string[] types) => new()
    {
        Path = TestPaths.ExampleAssembly,
        Types = types.ToList()
    };
}
