using System.CodeDom.Compiler;
using System.Reflection;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Extensions;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Logging;

namespace EmmyLuaDocxgen.AssemblyLoading;

internal sealed class AssemblyLoader
{
    private readonly ILogger _logger;
    private readonly TypeMapper _typeMapper;

    public AssemblyLoader(ILogger logger, TypeMapper typeMapper)
    {
        _logger = logger;
        _typeMapper = typeMapper;
    }

    public AssemblyLoadResult LoadAssembly(AssemblyOptions config)
    {
        var assemblyPath = Path.GetFullPath(config.Path);
        Console.WriteLine();
        _logger.LogInfo($"Loading assembly: {assemblyPath}");

        if (!File.Exists(assemblyPath))
        {
            _logger.LogWarning($"Assembly file not found: {assemblyPath}");
            return AssemblyLoadResult.NotFound;
        }

        Assembly? assembly;
        try
        {
            assembly = Assembly.LoadFrom(assemblyPath);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Loading assembly: {ex.Message}");
            LogLoaderExceptions(ex);
            return AssemblyLoadResult.Failed;
        }

        if (assembly == null)
        {
            return AssemblyLoadResult.Failed;
        }

        try
        {
            var types = CollectTypes(assembly, config.Types);
            _logger.LogInfo($"Found {types.Count} types to generate");

            var assemblyName = assembly.GetName();
            return new AssemblyLoadResult.Success(assembly, types, assemblyName.Name ?? assemblyName.FullName);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Collecting types: {ex.Message}");
            return AssemblyLoadResult.Failed;
        }
    }

    private List<Type> CollectTypes(Assembly assembly, List<string> typeFilters)
    {
        HashSet<string> filterUnused = typeFilters.ToHashSet();

        var duplicates = typeFilters.GroupBy(filter => filter)
                     .Where(group => group.Count() > 1)
                     .Select(group => group.Key);

        if (duplicates.Any())
        {
            _logger.LogWarning("Detected duplicate type filters:");
            foreach (string filter in duplicates)
            {
                _logger.LogWarning($"\"{filter}\"".Tab(4));
            }

            typeFilters = filterUnused.ToList();
            _logger.LogWarning("Removed duplicates!");
        }

        var types = assembly.GetTypes()
            .Concat(assembly.GetForwardedTypes())
            .Where(type => !type.IsGenericType && !type.IsSpecialName
                && !TypeHelper.IsCompilerGenerated(type)
                && !type.IsDefined(typeof(GeneratedCodeAttribute), inherit: false));

        if (typeFilters.Contains("*"))
        {
            return types.ToList();
        }

        types = types.Where(type =>
        {
            foreach (string filter in typeFilters)
            {
                if (filter.Contains('*')
                    ? _typeMapper.GetQualifiedTypeName(type).MatchesWildcard(filter)
                    : type == assembly.GetType(filter))
                {
                    filterUnused.Remove(filter);
                    return true;
                }
            }

            return false;
        });

        var result = types.ToList();

        if (filterUnused.Any())
        {
            _logger.LogWarning("Unused type filter:");
            foreach (string filter in filterUnused)
            {
                _logger.LogWarning(filter.Tab(4));
            }
        }

        return result;
    }

    private void LogLoaderExceptions(Exception ex)
    {
        if (ex is ReflectionTypeLoadException exception && exception.LoaderExceptions.Length > 0)
        {
            _logger.LogError("Loader exceptions:");
            foreach (var loaderException in exception.LoaderExceptions)
            {
                _logger.LogError(loaderException?.Message ?? "Unknown error");
            }
        }
    }
}
