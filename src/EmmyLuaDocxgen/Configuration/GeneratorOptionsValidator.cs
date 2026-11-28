using Microsoft.Extensions.Options;

namespace EmmyLuaDocxgen.Configuration;

internal sealed class GeneratorOptionsValidator : IValidateOptions<GeneratorOptions>
{
    public ValidateOptionsResult Validate(string? name, GeneratorOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.OutputDir))
        {
            failures.Add("outputDir is required.");
        }

        if (options.Assemblies.Count == 0)
        {
            failures.Add("assemblies must contain at least one entry.");
        }

        for (int i = 0; i < options.Assemblies.Count; i++)
        {
            var assembly = options.Assemblies[i];

            if (string.IsNullOrWhiteSpace(assembly.Path))
            {
                failures.Add($"assemblies[{i}].path is required.");
            }

            if (assembly.Types.Count == 0)
            {
                failures.Add($"assemblies[{i}].types must contain at least one filter.");
            }
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
