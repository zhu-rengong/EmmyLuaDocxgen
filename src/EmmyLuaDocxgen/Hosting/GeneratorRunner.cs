using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EmmyLuaDocxgen.Hosting;

internal sealed class GeneratorRunner
{
    private const int SuccessExitCode = 0;
    private const int ErrorExitCode = 1;

    private readonly DocumentationGenerator _generator;
    private readonly ILogger<GeneratorRunner> _logger;
    private readonly IOptions<GeneratorOptions> _options;

    public GeneratorRunner(
        DocumentationGenerator generator,
        IOptions<GeneratorOptions> options,
        ILogger<GeneratorRunner> logger)
    {
        _generator = generator;
        _options = options;
        _logger = logger;
    }

    public int Run()
    {
        GeneratorOptions options;

        try
        {
            options = _options.Value;
        }
        catch (OptionsValidationException ex)
        {
            foreach (string failure in ex.Failures)
            {
                _logger.LogError("{Failure}", failure);
            }

            return ErrorExitCode;
        }

        try
        {
            IReadOnlyList<string> generatedFiles = _generator.Generate(options);

            _logger.LogInformation("Documentation generated successfully in: {OutputDirectory}", Path.GetFullPath(options.OutputDir));
            _logger.LogInformation("Total files generated: {FileCount}", generatedFiles.Count);

            return SuccessExitCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Documentation generation failed.");
            return ErrorExitCode;
        }
    }
}
