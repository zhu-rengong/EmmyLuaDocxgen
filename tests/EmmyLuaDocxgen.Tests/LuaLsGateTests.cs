using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaLsGateTests
{
    [Fact]
    public void GeneratedOutputHasNoStructuralDiagnostics()
    {
        string? binary = LuaLsRunner.Locate();

        Assert.SkipWhen(binary is null, "lua-language-server not found");

        string outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Gate.{Guid.NewGuid():N}");

        try
        {
            Generate(outputDirectory);

            IReadOnlyList<LuaLsDiagnostic> diagnostics = LuaLsRunner.Check(outputDirectory);
            List<LuaLsDiagnostic> structural =
                [.. diagnostics.Where(LuaLsRunner.IsStructuralDiagnostic)];

            Assert.True(
                structural.Count == 0,
                string.Join(
                    Environment.NewLine,
                    structural.Select(diagnostic => $"{diagnostic.Code}: {diagnostic.Uri}: {diagnostic.Message}")));
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }

    [Fact]
    public void ExportedDocIndexCoversGeneratedClasses()
    {
        string? binary = LuaLsRunner.Locate();

        Assert.SkipWhen(binary is null, "lua-language-server not found");

        string outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Doc.{Guid.NewGuid():N}");

        try
        {
            Generate(outputDirectory);

            string? content = LuaLsRunner.ExportDoc(outputDirectory);

            Assert.NotNull(content);
            Assert.Contains("Example.Battle.BattleEntity", content, StringComparison.Ordinal);
            Assert.Contains("Example.Battle.BattleField", content, StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }

    private static void Generate(string outputDirectory)
    {
        var plan = new GenerationPlan(
            [
                new AssemblySpec(
                    TestPaths.ExampleAssembly,
                    ["Example.*", "GlobalEntity", "GlobalHandler", "GlobalKind"],
                    null)
            ],
            true,
            outputDirectory,
            "gate",
            []);

        var pipeline = new GenerationPipeline(
            new AssemblyLoader(NullLogger<AssemblyLoader>.Instance),
            new OutputWriter(NullLogger<OutputWriter>.Instance),
            NullLogger<GenerationPipeline>.Instance);

        pipeline.Run(plan, AppContext.BaseDirectory);
    }
}
