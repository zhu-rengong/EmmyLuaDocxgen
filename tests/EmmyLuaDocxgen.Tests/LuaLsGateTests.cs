using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaLsGateTests
{
    [Fact]
    public void GeneratedLibraryHasNoAnnotationDiagnostics()
    {
        string? executable = LuaLsRunner.Locate();

        Assert.SkipWhen(
            executable is null,
            "lua-language-server not found; set LUALS_BIN to enable the annotation gate.");

        string outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.LuaLs.{Guid.NewGuid():N}");

        try
        {
            Generate(outputDirectory);

            LuaLsRunner runner = new(executable!);
            IReadOnlyList<LuaLsDiagnostic> diagnostics = runner.Check(outputDirectory, outputDirectory);
            List<LuaLsDiagnostic> annotationDiagnostics =
                [.. diagnostics.Where(LuaLsRunner.IsAnnotationDiagnostic)];

            Assert.True(
                annotationDiagnostics.Count == 0,
                string.Join(
                    Environment.NewLine,
                    annotationDiagnostics
                        .Take(20)
                        .Select(diagnostic =>
                            $"{Path.GetFileName(diagnostic.Uri)}:{diagnostic.Line + 1} [{diagnostic.Code}] {diagnostic.Message}")));
        }
        finally
        {
            Delete(outputDirectory);
        }
    }

    [Fact]
    public void ExportedDocIndexCoversGeneratedClasses()
    {
        string? executable = LuaLsRunner.Locate();

        Assert.SkipWhen(
            executable is null,
            "lua-language-server not found; set LUALS_BIN to enable the documentation export gate.");

        string outputDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.LuaLsDoc.{Guid.NewGuid():N}");

        try
        {
            Generate(outputDirectory);

            LuaLsRunner runner = new(executable!);
            string docDirectory = Path.Combine(outputDirectory, "docs");
            Directory.CreateDirectory(docDirectory);
            runner.ExportDocs(outputDirectory, docDirectory, outputDirectory);

            string docPath = Path.Combine(docDirectory, "doc.json");
            Assert.True(File.Exists(docPath), $"doc.json was not produced in {docDirectory}.");

            string content = File.ReadAllText(docPath);
            Assert.Contains("CS.Example.Interop.InteropSamples", content, StringComparison.Ordinal);
            Assert.Contains("CS.Example.Battle.BattleEntity", content, StringComparison.Ordinal);
        }
        finally
        {
            Delete(outputDirectory);
        }
    }

    private static void Generate(string outputDirectory)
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
            "luals",
            []);

        var pipeline = new GenerationPipeline(
            new AssemblyLoader(NullLogger<AssemblyLoader>.Instance),
            new OutputWriter(NullLogger<OutputWriter>.Instance),
            NullLogger<GenerationPipeline>.Instance);

        pipeline.Run(plan, AppContext.BaseDirectory);
    }

    private static void Delete(string directory)
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
