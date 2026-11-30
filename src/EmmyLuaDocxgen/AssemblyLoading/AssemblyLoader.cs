using System.Reflection;
using System.Runtime.InteropServices;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Extensions;
using EmmyLuaDocxgen.Generation;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.AssemblyLoading;

internal sealed class AssemblyLoader
{
    private const string GeneratedCodeAttributeName = "System.CodeDom.Compiler.GeneratedCodeAttribute";
    private const string RuntimePathPrefix = "runtime:";

    private readonly ILogger<AssemblyLoader> _logger;

    public AssemblyLoader(ILogger<AssemblyLoader> logger)
    {
        _logger = logger;
    }

    public AssemblyLoadResult? LoadAssembly(AssemblyOptions config, IReadOnlyCollection<string> referencePaths)
    {
        string assemblyPath = ResolveAssemblyPath(config.Path);
        _logger.LogInformation("Loading assembly: {AssemblyPath}", assemblyPath);

        if (!File.Exists(assemblyPath))
        {
            _logger.LogWarning("Assembly file not found: {AssemblyPath}", assemblyPath);
            return null;
        }

        MetadataLoadContext? context = null;

        try
        {
            context = CreateMetadataLoadContext(assemblyPath, referencePaths);
            Assembly assembly = context.LoadFromAssemblyPath(assemblyPath);
            List<Type> types = CollectTypes(assembly, config.Types);

            _logger.LogInformation("Found {TypeCount} types to generate", types.Count);

            string assemblyName = assembly.GetName().Name ?? Path.GetFileNameWithoutExtension(assemblyPath);

            return new AssemblyLoadResult(context, assemblyName, types);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Loading assembly failed: {Message}", ex.Message);
            LogLoaderExceptions(ex);
            context?.Dispose();
            return null;
        }
    }

    internal static string ResolveAssemblyPath(string path) =>
        path.StartsWith(RuntimePathPrefix, StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), path[RuntimePathPrefix.Length..])
            : Path.GetFullPath(path);

    internal static MetadataLoadContext CreateMetadataLoadContext(string assemblyPath, IReadOnlyCollection<string> referencePaths)
    {
        var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        AddAssemblyDirectory(paths, RuntimeEnvironment.GetRuntimeDirectory());

        foreach (string referencePath in referencePaths)
        {
            AddAssemblyDirectory(paths, Path.GetDirectoryName(referencePath)!);
            paths[Path.GetFileName(referencePath)] = referencePath;
        }

        AddAssemblyDirectory(paths, Path.GetDirectoryName(assemblyPath)!);
        paths[Path.GetFileName(assemblyPath)] = assemblyPath;

        return new MetadataLoadContext(new PathAssemblyResolver(paths.Values));
    }

    private static void AddAssemblyDirectory(IDictionary<string, string> paths, string directory)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }

        foreach (var assemblyPath in Directory.GetFiles(directory, "*.dll"))
        {
            paths[Path.GetFileName(assemblyPath)] = assemblyPath;
        }
    }

    private List<Type> CollectTypes(Assembly assembly, IEnumerable<string> typeFilters)
    {
        HashSet<string> unusedFilters = new(StringComparer.Ordinal);
        HashSet<string> duplicatedFilters = new(StringComparer.Ordinal);

        foreach (string filter in typeFilters)
        {
            if (!unusedFilters.Add(filter))
            {
                duplicatedFilters.Add(filter);
            }
        }

        if (duplicatedFilters.Count > 0)
        {
            _logger.LogWarning("Detected duplicate type filters:");

            foreach (string filter in duplicatedFilters)
            {
                _logger.LogWarning("{Filter}", filter.Tab(4));
            }

            _logger.LogWarning("Removed duplicates!");
        }

        var types = assembly.GetTypes()
            .Concat(GetForwardedTypes(assembly))
            .Where(type => !type.IsSpecialName
                && !TypeHelper.IsCompilerGenerated(type)
                && !TypeHelper.HasCustomAttribute(type, GeneratedCodeAttributeName));

        if (unusedFilters.Contains("*"))
        {
            return types.ToList();
        }

        var result = new List<Type>();
        List<string> matchedFilters = [];

        foreach (Type type in types)
        {
            string filterName = TypeHelper.GetFilterName(type);
            string? matchedFilter = null;

            foreach (string filter in unusedFilters)
            {
                if (filter.Contains('*', StringComparison.Ordinal)
                        ? filterName.MatchesWildcard(filter)
                        : type == assembly.GetType(filter) || filterName == filter)
                {
                    matchedFilter = filter;
                    break;
                }
            }

            if (matchedFilter is null)
            {
                continue;
            }

            result.Add(type);
            matchedFilters.Add(matchedFilter);
        }

        foreach (string matchedFilter in matchedFilters)
        {
            unusedFilters.Remove(matchedFilter);
        }

        if (unusedFilters.Count > 0)
        {
            _logger.LogWarning("Unused type filter:");

            foreach (string filter in unusedFilters)
            {
                _logger.LogWarning("{Filter}", filter.Tab(4));
            }
        }

        return result;
    }

    private IEnumerable<Type> GetForwardedTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetForwardedTypes();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to read forwarded types.");
            return [];
        }
    }

    private void LogLoaderExceptions(Exception ex)
    {
        if (ex is ReflectionTypeLoadException exception && exception.LoaderExceptions.Length > 0)
        {
            _logger.LogError("Loader exceptions:");
            foreach (var loaderException in exception.LoaderExceptions)
            {
                _logger.LogError("{Message}", loaderException?.Message ?? "Unknown error");
            }
        }
    }
}
