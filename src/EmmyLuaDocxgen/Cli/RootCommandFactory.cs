using System.CommandLine;
using EmmyLuaDocxgen.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace EmmyLuaDocxgen.Cli;

internal static class RootCommandFactory
{
    private const int ErrorExitCode = 1;

    public static RootCommand Create()
    {
        var configArgument = new Argument<string?>("config")
        {
            Description = "Path to the JSONC configuration file.",
            Arity = ArgumentArity.ZeroOrOne
        };

        var configOption = new Option<string?>("--config", "-c")
        {
            Description = "Path to the JSONC configuration file."
        };

        var outputOption = new Option<string?>("--output", "-o")
        {
            Description = "Override the output directory specified in the configuration file."
        };

        var verboseOption = new Option<bool>("--verbose", "-v")
        {
            Description = "Enable verbose logging."
        };

        var rootCommand = new RootCommand("EmmyLua documentation generator for .NET assemblies.");
        rootCommand.Arguments.Add(configArgument);
        rootCommand.Options.Add(configOption);
        rootCommand.Options.Add(outputOption);
        rootCommand.Options.Add(verboseOption);

        rootCommand.SetAction((parseResult, cancellationToken) =>
            RunAsync(parseResult, configArgument, configOption, outputOption, verboseOption, cancellationToken));

        return rootCommand;
    }

    private static async Task<int> RunAsync(
        ParseResult parseResult,
        Argument<string?> configArgument,
        Option<string?> configOption,
        Option<string?> outputOption,
        Option<bool> verboseOption,
        CancellationToken cancellationToken)
    {
        var argumentPath = parseResult.GetValue(configArgument);
        var optionPath = parseResult.GetValue(configOption);

        if (!string.IsNullOrWhiteSpace(argumentPath) && !string.IsNullOrWhiteSpace(optionPath))
        {
            Console.Error.WriteLine("Specify the configuration file either as a positional argument or with --config, not both.");
            return ErrorExitCode;
        }

        var configPath = optionPath ?? argumentPath;
        if (string.IsNullOrWhiteSpace(configPath))
        {
            Console.Error.WriteLine("A configuration file is required. Run with --help for usage.");
            return ErrorExitCode;
        }

        try
        {
            var builder = CreateHostBuilder(configPath, parseResult.GetValue(outputOption), parseResult.GetValue(verboseOption));
            using var host = builder.Build();
            var runner = host.Services.GetRequiredService<GeneratorRunner>();

            return await runner.RunAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return ErrorExitCode;
        }
    }

    private static HostApplicationBuilder CreateHostBuilder(string configPath, string? outputDirectory, bool verbose)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = [],
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Configuration.Sources.Clear();

        var fullConfigPath = Path.GetFullPath(configPath);
        builder.Configuration.SetBasePath(Path.GetDirectoryName(fullConfigPath)!);
        builder.Configuration.AddJsonFile(Path.GetFileName(fullConfigPath), optional: false, reloadOnChange: false);

        builder.Logging.ClearProviders();
        builder.Logging.SetMinimumLevel(verbose ? LogLevel.Debug : LogLevel.Information);
        builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
        builder.Logging.AddFilter("System", LogLevel.Warning);
        builder.Logging.AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.IncludeScopes = false;
            options.ColorBehavior = LoggerColorBehavior.Enabled;
        });
        builder.Services.Configure<ConsoleLoggerOptions>(options => options.LogToStandardErrorThreshold = LogLevel.Error);

        builder.Services.AddGeneratorServices(builder.Configuration, outputDirectory);

        return builder;
    }
}
