using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua.Printing;
using EmmyLuaDocxgen.Output;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EmmyLuaDocxgen.Hosting;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGeneratorServices(
        this IServiceCollection services,
        IConfiguration configuration,
        string? outputDirectory)
    {
        services.AddOptions<GeneratorOptions>()
            .Bind(configuration)
            .ValidateDataAnnotations();

        services.AddSingleton<IValidateOptions<GeneratorOptions>, GeneratorOptionsValidator>();

        if (!string.IsNullOrWhiteSpace(outputDirectory))
        {
            services.PostConfigure<GeneratorOptions>(options => options.OutputDir = outputDirectory);
        }

        services.AddSingleton<AssemblyLoader>();
        services.AddSingleton<LuaSourcePrinter>();
        services.AddSingleton<LuaFileWriter>();
        services.AddSingleton<DocumentationGenerator>();
        services.AddSingleton<GeneratorRunner>();


        return services;
    }
}
