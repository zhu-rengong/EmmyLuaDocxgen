using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua.Printing;
using EmmyLuaDocxgen.Output;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmmyLuaDocxgen.Tests;

public sealed class SnapshotTests
{
    [Fact]
    public void GeneratedOutputMatchesSnapshot()
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Tests.{Guid.NewGuid():N}");

        try
        {
            var options = new GeneratorOptions
            {
                Assemblies =
                [
                    new AssemblyOptions
                    {
                        Path = TestPaths.ExampleAssembly,
                        Types = ["Example.*", "GlobalEntity", "GlobalHandler", "GlobalKind"]
                    },
                    new AssemblyOptions
                    {
                        Path = TestPaths.SecondExampleAssembly,
                        Types = ["Example.Second.*", "Example.Core.SharedMarker"]
                    }
                ],
                OutputDir = outputDirectory
            };

            var generator = new DocumentationGenerator(
                new AssemblyLoader(NullLogger<AssemblyLoader>.Instance),
                new LuaFileWriter(NullLogger<LuaFileWriter>.Instance, new LuaSourcePrinter()),
                NullLogger<DocumentationGenerator>.Instance);
            generator.Generate(options);

            AssertDirectoriesEqual(TestPaths.Snapshots, outputDirectory);
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }

    private static void AssertDirectoriesEqual(string expectedDirectory, string actualDirectory)
    {
        var expectedFiles = Directory.GetFiles(expectedDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(expectedDirectory, path))
            .Order(StringComparer.Ordinal)
            .ToArray();
        var actualFiles = Directory.GetFiles(actualDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(actualDirectory, path))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expectedFiles, actualFiles);

        foreach (var relativePath in expectedFiles)
        {
            var expected = File.ReadAllBytes(Path.Combine(expectedDirectory, relativePath));
            var actual = File.ReadAllBytes(Path.Combine(actualDirectory, relativePath));

            Assert.True(expected.AsSpan().SequenceEqual(actual), $"Snapshot mismatch: {relativePath}");
        }
    }
}
