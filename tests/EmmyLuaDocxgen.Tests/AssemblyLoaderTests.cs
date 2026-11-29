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
        var result = loader.LoadAssembly(CreateOptions("*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity");
            Assert.Contains(success.Types, type => type.FullName == "Example.Core.Entity+Metadata");
            Assert.Contains(success.Types, type => type.FullName == "GlobalEntity");
            Assert.Contains(success.Types, type => type.FullName == "Example.Types.Box`1");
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
    public void LoadsRuntimeAssemblyByPrefix()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(new AssemblyOptions
            {
                Path = "runtime:System.Private.CoreLib.dll",
                Types = ["System.DateTime"]
            });

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            var type = Assert.Single(success.Types);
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
            .LoadAssembly(CreateOptions("Example.Types.Box`1"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            var type = Assert.Single(success.Types);
            Assert.True(type.IsGenericTypeDefinition);
            Assert.Equal("Example.Types.Box`1", type.FullName);
        }
    }

    [Fact]
    public void LoadsGenericTypesByNamespaceWildcard()
    {
        var result = new AssemblyLoader(new TestLogger<AssemblyLoader>())
            .LoadAssembly(CreateOptions("Example.Types.*"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Contains(success.Types, type => type.FullName == "Example.Types.Box`1");
            Assert.Contains(success.Types, type => type.FullName == "Example.Types.IntBox");
        }
    }

    [Fact]
    public void DoesNotMatchGenericTypeByStrippedName()
    {
        var logger = new TestLogger<AssemblyLoader>();
        var result = new AssemblyLoader(logger).LoadAssembly(CreateOptions("Example.Types.Box"));

        var success = Assert.IsType<AssemblyLoadResult.Success>(result);
        using (success)
        {
            Assert.Empty(success.Types);
        }

        Assert.Contains(logger.Entries, entry =>
            entry.Level == LogLevel.Warning && entry.Message == "Unused type filter:");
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
