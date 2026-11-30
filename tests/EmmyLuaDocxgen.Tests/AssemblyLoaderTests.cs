using System.Reflection;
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
        var result = loader.LoadAssembly(CreateOptions("*"), []);

        Assert.NotNull(result);
        using (result)
        {
            Assert.Contains(result.Types, type => type.FullName == "Example.Core.Entity");
            Assert.Contains(result.Types, type => type.FullName == "Example.Core.Entity+Metadata");
            Assert.Contains(result.Types, type => type.FullName == "GlobalEntity");
            Assert.Contains(result.Types, type => type.FullName == "Example.Types.Box`1");
            Assert.Equal("Example", result.AssemblyName);
        }
    }

    [Fact]
    public void LoadsTypesByNamespaceWildcard()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.*"), []);

        Assert.NotNull(result);
        using (result)
        {
            Assert.Contains(result.Types, type => type.FullName == "Example.Core.Entity");
            Assert.Contains(result.Types, type => type.FullName == "Example.Core.Entity+Metadata");
            Assert.DoesNotContain(result.Types, type => type.FullName == "Example.Battle.BattleEntity");
        }
    }

    [Fact]
    public void LoadsTypeByExactName()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.IEntity"), []);

        Assert.NotNull(result);
        using (result)
        {
            var type = Assert.Single(result.Types);
            Assert.Equal("Example.Core.IEntity", type.FullName);
        }
    }

    [Fact]
    public void LoadsRuntimeAssemblyByPrefix()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(
                new AssemblyOptions
                {
                    Path = "runtime:System.Private.CoreLib.dll",
                    Types = ["System.DateTime"]
                },
                []);

        Assert.NotNull(result);
        using (result)
        {
            var type = Assert.Single(result.Types);
            Assert.Equal("System.DateTime", type.FullName);
        }
    }

    [Fact]
    public void ResolvesReferencesFromOtherConfiguredDirectories()
    {
        var referenceDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var assemblyDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(referenceDirectory);
        Directory.CreateDirectory(assemblyDirectory);

        try
        {
            var referencePath = Path.Combine(referenceDirectory, "Example.dll");
            var assemblyPath = Path.Combine(assemblyDirectory, "Example.Second.dll");
            File.Copy(TestPaths.ExampleAssembly, referencePath);
            File.Copy(TestPaths.SecondExampleAssembly, assemblyPath);

            using var context = AssemblyLoader.CreateMetadataLoadContext(assemblyPath, [referencePath]);
            var assembly = context.LoadFromAssemblyName(new AssemblyName("Example"));

            Assert.Equal("Example", assembly.GetName().Name);
        }
        finally
        {
            Directory.Delete(referenceDirectory, recursive: true);
            Directory.Delete(assemblyDirectory, recursive: true);
        }
    }

    [Fact]
    public void DoesNotResolveReferencesOutsideConfiguredDirectories()
    {
        var referenceDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var assemblyDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(referenceDirectory);
        Directory.CreateDirectory(assemblyDirectory);

        try
        {
            File.Copy(TestPaths.ExampleAssembly, Path.Combine(referenceDirectory, "Example.dll"));
            var assemblyPath = Path.Combine(assemblyDirectory, "Example.Second.dll");
            File.Copy(TestPaths.SecondExampleAssembly, assemblyPath);

            using var context = AssemblyLoader.CreateMetadataLoadContext(assemblyPath, []);
            Assert.Throws<FileNotFoundException>(() => context.LoadFromAssemblyName(new AssemblyName("Example")));
        }
        finally
        {
            Directory.Delete(referenceDirectory, recursive: true);
            Directory.Delete(assemblyDirectory, recursive: true);
        }
    }

    [Fact]
    public void LoadsGenericTypeByClrName()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Types.Box`1"), []);

        Assert.NotNull(result);
        using (result)
        {
            var type = Assert.Single(result.Types);
            Assert.True(type.IsGenericTypeDefinition);
            Assert.Equal("Example.Types.Box`1", type.FullName);
        }
    }

    [Fact]
    public void LoadsGenericTypesByNamespaceWildcard()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Types.*"), []);

        Assert.NotNull(result);
        using (result)
        {
            Assert.Contains(result.Types, type => type.FullName == "Example.Types.Box`1");
            Assert.Contains(result.Types, type => type.FullName == "Example.Types.IntBox");
        }
    }

    [Fact]
    public void DoesNotMatchGenericTypeByStrippedName()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("Example.Types.Box"), []);

        Assert.NotNull(result);
        using (result)
        {
            Assert.Empty(result.Types);
        }

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Unused type filter:");
    }

    [Fact]
    public void LoadsNestedTypeByFullName()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Core.Entity+Metadata"), []);

        Assert.NotNull(result);
        using (result)
        {
            var type = Assert.Single(result.Types);
            Assert.Equal("Example.Core.Entity+Metadata", type.FullName);
        }
    }

    [Fact]
    public void WarnsAboutDuplicateFilters()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("*", "*"), []);

        Assert.NotNull(result);
        result.Dispose();

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Removed duplicates!");
    }

    [Fact]
    public void WarnsAboutUnusedFilters()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("Example.DoesNotExist.*"), []);

        Assert.NotNull(result);
        using (result)
        {
            Assert.Empty(result.Types);
        }

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Unused type filter:");
    }

    [Fact]
    public void ReturnsNullForMissingAssembly()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(new AssemblyOptions { Path = missingPath, Types = ["*"] }, []);

        Assert.Null(result);
    }

    [Fact]
    public void ReturnsNullForInvalidAssembly()
    {
        var invalidPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        File.WriteAllText(invalidPath, "not an assembly");

        try
        {
            var logger = new TestLogger<AssemblyLoader>();
            var result = new AssemblyLoader(logger)
                .LoadAssembly(new AssemblyOptions { Path = invalidPath, Types = ["*"] }, []);

            Assert.Null(result);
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
