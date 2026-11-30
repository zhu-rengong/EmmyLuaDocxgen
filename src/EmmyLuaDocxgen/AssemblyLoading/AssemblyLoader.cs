using System.Reflection;
using System.Runtime.InteropServices;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.AssemblyLoading;

internal sealed class LoadedAssembly(
    string name,
    string path,
    IReadOnlyList<Type> types) : IDisposable
{
    public string Name { get; } = name;

    public string Path { get; } = path;

    public IReadOnlyList<Type> Types { get; } = types;

    public void Dispose()
    {
    }
}

internal sealed class AssemblySet(IReadOnlyList<LoadedAssembly> assemblies, MetadataLoadContext context) : IDisposable
{
    public IReadOnlyList<LoadedAssembly> Assemblies { get; } = assemblies;

    public void Dispose()
    {
        foreach (LoadedAssembly assembly in Assemblies)
        {
            assembly.Dispose();
        }

        context.Dispose();
    }
}

internal sealed class AssemblyLoader(ILogger<AssemblyLoader> logger)
{
    private const string RuntimePathPrefix = "runtime:";
    private const string GeneratedCodeAttributeName = "System.CodeDom.Compiler.GeneratedCodeAttribute";

    public AssemblySet Load(GenerationPlan plan, string baseDirectory)
    {
        List<string> referencePaths = [];

        foreach (AssemblySpec spec in plan.Assemblies)
        {
            referencePaths.Add(ResolvePath(spec.Path, baseDirectory));
        }

        MetadataLoadContext context = CreateContext(referencePaths);
        List<LoadedAssembly> loaded = [];
        HashSet<string> loadedNames = new(StringComparer.OrdinalIgnoreCase);

        try
        {
            foreach (AssemblySpec spec in plan.Assemblies)
            {
                string path = ResolvePath(spec.Path, baseDirectory);

                if (!File.Exists(path))
                {
                    logger.LogWarning("Assembly file not found: {AssemblyPath}", path);

                    continue;
                }

                string simpleName = AssemblyName.GetAssemblyName(path).Name ?? Path.GetFileNameWithoutExtension(path);

                if (!loadedNames.Add(simpleName))
                {
                    logger.LogDebug("Skipped duplicate assembly {AssemblyName} ({AssemblyPath})", simpleName, path);

                    continue;
                }

                List<Type> types;

                try
                {
                    Assembly assembly = context.LoadFromAssemblyPath(path);
                    types = CollectTypes(assembly, spec.Types);
                }
                catch (FileLoadException exception)
                {
                    logger.LogWarning(
                        "Assembly {AssemblyName} could not be loaded ({AssemblyPath}): {Message}",
                        simpleName,
                        path,
                        exception.Message);

                    continue;
                }

                logger.LogInformation(
                    "Loaded {TypeCount} types from {AssemblyName} ({AssemblyPath})",
                    types.Count,
                    simpleName,
                    path);

                loaded.Add(new LoadedAssembly(simpleName, path, types));
            }

            return new AssemblySet(loaded, context);
        }
        catch
        {
            foreach (LoadedAssembly assembly in loaded)
            {
                assembly.Dispose();
            }

            context.Dispose();

            throw;
        }
    }

    public static string ResolvePath(string path, string baseDirectory) =>
        path.StartsWith(RuntimePathPrefix, StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), path[RuntimePathPrefix.Length..])
            : Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(baseDirectory, path));

    private MetadataLoadContext CreateContext(IReadOnlyCollection<string> referencePaths)
    {
        var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        AddDirectory(paths, RuntimeEnvironment.GetRuntimeDirectory());

        foreach (string referencePath in referencePaths)
        {
            AddDirectory(paths, Path.GetDirectoryName(referencePath)!);
        }

        foreach (string referencePath in referencePaths)
        {
            paths[Path.GetFileName(referencePath)] = referencePath;
        }

        return new MetadataLoadContext(new PathAssemblyResolver(paths.Values));
    }

    private static bool IsDocumentableName(string clrName) =>
        !clrName.Contains('<', StringComparison.Ordinal)
        && !clrName.Contains('>', StringComparison.Ordinal);

    private static void AddDirectory(IDictionary<string, string> paths, string directory)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }

        foreach (string assemblyPath in Directory.GetFiles(directory, "*.dll"))
        {
            paths[Path.GetFileName(assemblyPath)] = assemblyPath;
        }
    }

    private List<Type> CollectTypes(Assembly assembly, IReadOnlyList<string> filters)
    {
        List<Type> all = [];

        try
        {
            all.AddRange(assembly.GetTypes());
        }
        catch (ReflectionTypeLoadException exception)
        {
            logger.LogWarning("Partial type load for {AssemblyName}: {Message}", assembly.GetName().Name, exception.Message);

            foreach (Type? type in exception.Types)
            {
                if (type is not null)
                {
                    all.Add(type);
                }
            }
        }

        try
        {
            all.AddRange(assembly.GetForwardedTypes());
        }
        catch (Exception exception)
        {
            logger.LogDebug("Forwarded types unavailable for {AssemblyName}: {Message}", assembly.GetName().Name, exception.Message);
        }

        IEnumerable<Type> candidates = all
            .Where(type => !type.IsSpecialName
                && !RuntimeAttributes.HasAttribute(type, GeneratedCodeAttributeName)
                && !RuntimeAttributes.HasAttribute(type, RuntimeAttributes.CompilerGenerated)
                && IsDocumentableName(TypeIdentity.GetClrName(type)));

        if (filters.Contains("*", StringComparer.Ordinal))
        {
            return [.. candidates];
        }

        List<Type> result = [];
        HashSet<string> matched = new(StringComparer.Ordinal);

        foreach (Type type in candidates)
        {
            string filterName = TypeIdentity.GetClrName(type);

            foreach (string filter in filters)
            {
                if (filter.Contains('*', StringComparison.Ordinal)
                        ? WildcardFilter.Matches(filterName, filter)
                        : filterName == filter)
                {
                    matched.Add(filter);
                    result.Add(type);

                    break;
                }
            }
        }

        foreach (string filter in filters)
        {
            if (!matched.Contains(filter))
            {
                logger.LogWarning("Unused type filter: {Filter}", filter);
            }
        }

        return result;
    }
}
