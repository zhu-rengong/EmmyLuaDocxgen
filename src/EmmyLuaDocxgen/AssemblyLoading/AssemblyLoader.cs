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

    public AssemblyLoadResult LoadAssembly(AssemblyOptions config, IReadOnlyCollection<string>? referencePaths = null)
    {
        var assemblyPath = ResolveAssemblyPath(config.Path);
        _logger.LogInformation("Loading assembly: {AssemblyPath}", assemblyPath);

        if (!File.Exists(assemblyPath))
        {
            _logger.LogWarning("Assembly file not found: {AssemblyPath}", assemblyPath);
            return AssemblyLoadResult.NotFound;
        }

        referencePaths ??= Array.Empty<string>();

        foreach (var referencePath in referencePaths)
        {
            if (!File.Exists(referencePath))
            {
                _logger.LogDebug("Reference assembly not found: {ReferencePath}", referencePath);
            }
        }

        MetadataLoadContext? context = null;

        try
        {
            context = CreateMetadataLoadContext(assemblyPath, referencePaths);
            var assembly = context.LoadFromAssemblyPath(assemblyPath);
            var types = CollectTypes(assembly, config.Types);

            _logger.LogInformation("Found {TypeCount} types to generate", types.Count);

            var assemblyName = assembly.GetName().Name ?? Path.GetFileNameWithoutExtension(assemblyPath);
            return new AssemblyLoadResult.Success(context, assembly, types, assemblyName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Loading assembly failed: {Message}", ex.Message);
            LogLoaderExceptions(ex);
            context?.Dispose();
            return AssemblyLoadResult.Failed;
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
        }

        foreach (string referencePath in referencePaths)
        {
            if (File.Exists(referencePath))
            {
                paths[Path.GetFileName(referencePath)] = referencePath;
            }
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

    private List<Type> CollectTypes(Assembly assembly, List<string> typeFilters)
    {
        HashSet<string> filterUnused = typeFilters.ToHashSet();

        var duplicates = typeFilters.GroupBy(filter => filter)
                     .Where(group => group.Count() > 1)
                     .Select(group => group.Key)
                     .ToList();

        if (duplicates.Count > 0)
        {
            _logger.LogWarning("Detected duplicate type filters:");
            foreach (string filter in duplicates)
            {
                _logger.LogWarning("{Filter}", filter.Tab(4));
            }

            typeFilters = filterUnused.ToList();
            _logger.LogWarning("Removed duplicates!");
        }

        var types = assembly.GetTypes()
            .Concat(GetForwardedTypes(assembly))
            .Where(type => !type.IsSpecialName
                && !TypeHelper.IsCompilerGenerated(type)
                && !TypeHelper.HasCustomAttribute(type, GeneratedCodeAttributeName));

        if (typeFilters.Contains("*"))
        {
            return types.ToList();
        }

        types = types.Where(type =>
        {
            foreach (string filter in typeFilters)
            {
                if (filter.Contains('*')
                    ? TypeHelper.GetFilterName(type).MatchesWildcard(filter)
                    : type == assembly.GetType(filter) || TypeHelper.GetFilterName(type) == filter)
                {
                    filterUnused.Remove(filter);
                    return true;
                }
            }

            return false;
        });

        var result = types.ToList();

        if (filterUnused.Count > 0)
        {
            _logger.LogWarning("Unused type filter:");
            foreach (string filter in filterUnused)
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
