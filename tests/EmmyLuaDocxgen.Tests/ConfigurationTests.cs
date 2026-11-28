using System.ComponentModel.DataAnnotations;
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
        var options = new GeneratorOptions();
        var results = Validate(options);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(GeneratorOptions.Assemblies)));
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
        Assert.Contains(result.Failures!, failure => failure.Contains("path", StringComparison.Ordinal));
        Assert.Contains(result.Failures!, failure => failure.Contains("types", StringComparison.Ordinal));
    }

    [Fact]
    public void AcceptsValidOptions()
    {
        var options = new GeneratorOptions
        {
            Assemblies = [new AssemblyOptions { Path = "Example.dll", Types = ["*"] }]
        };

        Assert.Empty(Validate(options));
        Assert.True(new GeneratorOptionsValidator().Validate(null, options).Succeeded);
    }

    private static List<ValidationResult> Validate(GeneratorOptions options)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true);
        return results;
    }
}
