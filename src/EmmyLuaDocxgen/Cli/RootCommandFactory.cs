using System.CommandLine;
using EmmyLuaDocxgen.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace EmmyLuaDocxgen.Cli;

internal static class RootCommandFactory
{
    private const int ExitCodeError = 1;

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

        var profileOption = new Option<string?>("--profile", "-p")
        {
            Description = "Profile to generate. Use '*' to list available profiles."
        };

        var outputOption = new Option<string?>("--output", "-o")
        {
            Description = "Override the output directory defined by the profile."
        };

        var verboseOption = new Option<bool>("--verbose", "-v")
        {
            Description = "Enable verbose logging."
        };

        var rootCommand = new RootCommand("EmmyLua documentation generator for .NET assemblies.");
        rootCommand.Arguments.Add(configArgument);
        rootCommand.Options.Add(configOption);
        rootCommand.Options.Add(profileOption);
        rootCommand.Options.Add(outputOption);
        rootCommand.Options.Add(verboseOption);

        rootCommand.SetAction(parseResult => Run(
            parseResult,
            configArgument,
            configOption,
            profileOption,
            outputOption,
            verboseOption));

        return rootCommand;
    }

    private static int Run(
        ParseResult parseResult,
        Argument<string?> configArgument,
        Option<string?> configOption,
        Option<string?> profileOption,
        Option<string?> outputOption,
        Option<bool> verboseOption)
    {
        string? argumentPath = parseResult.GetValue(configArgument);
        string? optionPath = parseResult.GetValue(configOption);

        if (!string.IsNullOrWhiteSpace(argumentPath) && !string.IsNullOrWhiteSpace(optionPath))
        {
            Console.Error.WriteLine("Specify the configuration file either as a positional argument or with --config, not both.");

            return ExitCodeError;
        }

        string? configPath = optionPath ?? argumentPath;

        if (string.IsNullOrWhiteSpace(configPath))
        {
            Console.Error.WriteLine("A configuration file is required. Run with --help for usage.");

            return ExitCodeError;
        }

        try
        {
            using IHost host = CreateHost(parseResult.GetValue(verboseOption));

            return host.Services.GetRequiredService<GeneratorRunner>().Run(
                configPath,
                parseResult.GetValue(profileOption),
                parseResult.GetValue(outputOption));
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);

            return ExitCodeError;
        }
    }

    private static IHost CreateHost(bool verbose)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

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

        builder.Services.AddGeneratorServices();

        return builder.Build();
    }
}
