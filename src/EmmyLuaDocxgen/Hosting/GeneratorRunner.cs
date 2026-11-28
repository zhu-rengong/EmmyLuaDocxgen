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

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        GeneratorOptions options;

        try
        {
            options = _options.Value;
        }
        catch (OptionsValidationException ex)
        {
            foreach (var failure in ex.Failures)
            {
                _logger.LogError("{Failure}", failure);
            }

            return ErrorExitCode;
        }

        try
        {
            await _generator.GenerateAsync(options, cancellationToken);

            _logger.LogInformation("Documentation generated successfully in: {OutputDirectory}", Path.GetFullPath(options.OutputDir));
            _logger.LogInformation("Total files generated: {FileCount}", _generator.GetGeneratedFiles().Count);

            return SuccessExitCode;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Documentation generation was cancelled.");
            return ErrorExitCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Documentation generation failed.");
            return ErrorExitCode;
        }
    }
}
