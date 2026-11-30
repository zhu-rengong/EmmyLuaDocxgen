using EmmyLuaDocxgen.Cli;

namespace EmmyLuaDocxgen.Tests;

public sealed class CliTests
{
    [Fact]
    public void RejectsMissingConfiguration()
    {
        Assert.Equal(1, Invoke([]));
    }

    [Fact]
    public void RejectsPositionalAndOptionTogether()
    {
        Assert.Equal(1, Invoke(["config.jsonc", "--config", "config.jsonc"]));
    }

    [Fact]
    public void ShowsHelp()
    {
        Assert.Equal(0, Invoke(["--help"]));
    }

    [Fact]
    public void ShowsVersion()
    {
        Assert.Equal(0, Invoke(["--version"]));
    }

    [Fact]
    public void GeneratesToOutputOverride()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Cli.{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);

        try
        {
            string configPath = Path.Combine(tempDirectory, "config.jsonc");
            string escapedAssemblyPath = TestPaths.ExampleAssembly.Replace("\\", "\\\\", StringComparison.Ordinal);
            string json = $$"""
            {
              "assemblies": [
                { "path": "{{escapedAssemblyPath}}", "types": ["Example.*"] }
              ],
              "outputDir": "ignored"
            }
            """;
            File.WriteAllText(configPath, json);

            string outputDirectory = Path.Combine(tempDirectory, "generated");
            int exitCode = Invoke(["--config", configPath, "--output", outputDirectory, "--verbose"]);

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
    public void RejectsInvalidConfiguration()
    {
        string configPath = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Invalid.{Guid.NewGuid():N}.jsonc");
        File.WriteAllText(configPath, """{ "assemblies": [] }""");

        try
        {
            Assert.Equal(1, Invoke(["--config", configPath]));
        }
        finally
        {
            File.Delete(configPath);
        }
    }

    [Fact]
    public void RejectsMissingConfigurationFile()
    {
        string configPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.jsonc");

        Assert.Equal(1, Invoke(["--config", configPath]));
    }

    private static int Invoke(string[] args) => RootCommandFactory.Create().Parse(args).Invoke();
}
