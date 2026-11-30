using System.Text;
using EmmyLuaDocxgen.Configuration;
using Microsoft.Extensions.Configuration;

namespace EmmyLuaDocxgen.Tests;

public sealed class ConfigurationTests
{
    [Fact]
    public void BindsJsoncWithCommentsAndTrailingCommas()
    {
        const string json = """
        {
          // assemblies to scan
          "assemblies": [
            {
              "path": "Example.dll",
              "types": ["Example.*"],
            },
          ],
          "outputDir": "generated",
        }
        """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var configuration = new ConfigurationBuilder().AddJsonStream(stream).Build();
        var options = new GeneratorOptions();

        configuration.Bind(options);

        Assert.Single(options.Assemblies);
        Assert.Equal("Example.dll", options.Assemblies[0].Path);
        Assert.Equal(new[] { "Example.*" }, options.Assemblies[0].Types);
        Assert.Equal("generated", options.OutputDir);
    }

    [Fact]
    public void UsesDefaultOutputDirectoryWhenMissing()
    {
        const string json = """
        {
          "assemblies": [
            { "path": "Example.dll", "types": ["*"] }
          ]
        }
        """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var configuration = new ConfigurationBuilder().AddJsonStream(stream).Build();
        var options = new GeneratorOptions();

        configuration.Bind(options);

        Assert.Equal("output", options.OutputDir);
    }

    [Fact]
    public void RejectsEmptyAssemblies()
    {
        var result = new GeneratorOptionsValidator().Validate(null, new GeneratorOptions());

        Assert.True(result.Failed);
        Assert.Contains(result.Failures!, failure => failure.Contains("assemblies", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsEmptyAssemblyPathAndTypes()
    {
        var options = new GeneratorOptions
        {
            Assemblies = [new AssemblyOptions()]
        };
        var result = new GeneratorOptionsValidator().Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(result.Failures!, failure => failure.Contains("assemblies[0].path", StringComparison.Ordinal));
        Assert.Contains(result.Failures!, failure => failure.Contains("assemblies[0].types", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsBlankOutputDirectory()
    {
        var options = new GeneratorOptions
        {
            Assemblies = [new AssemblyOptions { Path = "Example.dll", Types = ["*"] }],
            OutputDir = " "
        };
        var result = new GeneratorOptionsValidator().Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(result.Failures!, failure => failure.Contains("outputDir", StringComparison.Ordinal));
    }

    [Fact]
    public void AcceptsValidOptions()
    {
        var options = new GeneratorOptions
        {
            Assemblies = [new AssemblyOptions { Path = "Example.dll", Types = ["*"] }]
        };

        Assert.True(new GeneratorOptionsValidator().Validate(null, options).Succeeded);
    }
}
