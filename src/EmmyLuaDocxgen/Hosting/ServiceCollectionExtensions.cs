using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.DependencyInjection;

namespace EmmyLuaDocxgen.Hosting;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGeneratorServices(this IServiceCollection services)
    {
        services.AddSingleton<AssemblyLoader>();
        services.AddSingleton<OutputWriter>();
        services.AddSingleton<GenerationPipeline>();
        services.AddSingleton<GeneratorRunner>();

        return services;
    }
}
