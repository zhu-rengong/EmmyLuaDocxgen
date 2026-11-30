using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmmyLuaDocxgen.Tests;

public sealed class SnapshotTests
{
    [Fact]
    public void GeneratedOutputMatchesSnapshot()
    {
        string outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Tests.{Guid.NewGuid():N}");

        try
        {
            var plan = new GenerationPlan(
                [
                    new AssemblySpec(
                        TestPaths.ExampleAssembly,
                        ["Example.*", "GlobalEntity", "GlobalHandler", "GlobalKind"],
                        null),
                    new AssemblySpec(
                        TestPaths.SecondExampleAssembly,
                        ["Example.Second.*", "Example.Core.SharedMarker"],
                        null)
                ],
                true,
                outputDirectory,
                "snapshot",
                []);

            var pipeline = new GenerationPipeline(
                new AssemblyLoader(NullLogger<AssemblyLoader>.Instance),
                new OutputWriter(NullLogger<OutputWriter>.Instance),
                NullLogger<GenerationPipeline>.Instance);

            pipeline.Run(plan, AppContext.BaseDirectory);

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
        string[] expectedFiles = [.. Directory.GetFiles(expectedDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(expectedDirectory, path))
            .Order(StringComparer.Ordinal)];
        string[] actualFiles = [.. Directory.GetFiles(actualDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(actualDirectory, path))
            .Order(StringComparer.Ordinal)];

        Assert.Equal(expectedFiles, actualFiles);

        foreach (string relativePath in expectedFiles)
        {
            byte[] expected = File.ReadAllBytes(Path.Combine(expectedDirectory, relativePath));
            byte[] actual = File.ReadAllBytes(Path.Combine(actualDirectory, relativePath));

            Assert.True(expected.AsSpan().SequenceEqual(actual), $"Snapshot mismatch: {relativePath}");
        }
    }
}
