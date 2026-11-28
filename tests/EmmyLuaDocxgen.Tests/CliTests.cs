using System.CommandLine;
using EmmyLuaDocxgen.Cli;

namespace EmmyLuaDocxgen.Tests;

public sealed class CliTests
{
    [Fact]
    public async Task RejectsMissingConfiguration()
    {
        var exitCode = await InvokeAsync([]);

        Assert.Equal(1, exitCode);
    }

    [Fact]
    public async Task RejectsPositionalAndOptionTogether()
    {
        var exitCode = await InvokeAsync(["config.jsonc", "--config", "config.jsonc"]);

        Assert.Equal(1, exitCode);
    }

    [Fact]
    public async Task ShowsHelp()
    {
        Assert.Equal(0, await InvokeAsync(["--help"]));
    }

    [Fact]
    public async Task ShowsVersion()
    {
        Assert.Equal(0, await InvokeAsync(["--version"]));
    }

    [Fact]
    public async Task GeneratesToOutputOverride()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Cli.{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var configPath = Path.Combine(tempDirectory, "config.jsonc");
            var escapedAssemblyPath = TestPaths.ExampleAssembly.Replace("\\", "\\\\", StringComparison.Ordinal);
            var json = $$"""
            {
              "assemblies": [
                { "path": "{{escapedAssemblyPath}}", "types": ["Example.*"] }
              ],
              "outputDir": "ignored"
            }
            """;
            await File.WriteAllTextAsync(configPath, json, TestContext.Current.CancellationToken);

            var outputDirectory = Path.Combine(tempDirectory, "generated");
            var exitCode = await InvokeAsync(["--config", configPath, "--output", outputDirectory, "--verbose"]);

            Assert.Equal(0, exitCode);
            Assert.True(File.Exists(Path.Combine(outputDirectory, "global.lua")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "Example", "Example", "Core.lua")));
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task RejectsInvalidConfiguration()
    {
        var configPath = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Invalid.{Guid.NewGuid():N}.jsonc");
        await File.WriteAllTextAsync(configPath, """{ "assemblies": [] }""", TestContext.Current.CancellationToken);

        try
        {
            Assert.Equal(1, await InvokeAsync(["--config", configPath]));
        }
        finally
        {
            File.Delete(configPath);
        }
    }

    [Fact]
    public async Task RejectsMissingConfigurationFile()
    {
        var configPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.jsonc");

        Assert.Equal(1, await InvokeAsync(["--config", configPath]));
    }

    private static Task<int> InvokeAsync(string[] args)
    {
        var parseResult = RootCommandFactory.Create().Parse(args);
        return parseResult.InvokeAsync(new InvocationConfiguration(), TestContext.Current.CancellationToken);
    }
}
