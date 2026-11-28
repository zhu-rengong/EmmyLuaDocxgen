using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        if (!string.IsNullOrWhiteSpace(outputDirectory))
        {
            services.PostConfigure<GeneratorOptions>(options => options.OutputDir = outputDirectory);
        }

        services.AddSingleton<DocumentationGenerator>();
        services.AddSingleton<GeneratorRunner>();

        return services;
    }
}
