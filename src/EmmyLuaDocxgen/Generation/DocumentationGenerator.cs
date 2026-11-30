using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Validation;
using EmmyLuaDocxgen.Output;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Generation;

internal sealed class DocumentationGenerator(
    AssemblyLoader assemblyLoader,
    LuaFileWriter fileWriter,
    ILogger<DocumentationGenerator> logger)
{
    public IReadOnlyList<string> Generate(GeneratorOptions config)
    {
        Directory.CreateDirectory(config.OutputDir);

        List<(AssemblyLoadResult Loaded, AssemblyOptions Options)> loadedAssemblies = [];
        List<string> referencePaths = config.Assemblies
            .Select(assembly => AssemblyLoader.ResolveAssemblyPath(assembly.Path))
            .ToList();

        try
        {
            foreach (AssemblyOptions assemblyOptions in config.Assemblies)
            {
                AssemblyLoadResult? loaded = assemblyLoader.LoadAssembly(assemblyOptions, referencePaths);

                if (loaded is not null)
                {
                    loadedAssemblies.Add((loaded, assemblyOptions));
                }
            }

            HashSet<string> documentedTypeNames = loadedAssemblies
                .SelectMany(loaded => loaded.Loaded.Types)
                .Select(TypeHelper.GetQualifiedTypeName)
                .ToHashSet(StringComparer.Ordinal);
            var externalTypes = new ExternalTypeRegistry(documentedTypeNames);
            List<string> namespaces = [];
            List<string> generatedFiles = [];

            foreach (var (loaded, options) in loadedAssemblies)
            {
                var typeGenerator = new TypeGenerator(new TypeMapper(externalTypes), options.IncludeNonPublic);
                generatedFiles.AddRange(WriteAssemblyTypes(loaded, typeGenerator, config.OutputDir, namespaces));
            }

            var luaGlobal = new LuaGlobal
            {
                Namespaces = namespaces,
                ExternalTypes = [.. externalTypes.GetStubs()]
            };

            LuaDocValidator.Validate(luaGlobal);
            generatedFiles.Add(fileWriter.WriteGlobal(luaGlobal, config.OutputDir));

            return generatedFiles;
        }
        finally
        {
            foreach (var (loaded, _) in loadedAssemblies)
            {
                loaded.Dispose();
            }
        }
    }

    private List<string> WriteAssemblyTypes(
        AssemblyLoadResult loaded,
        TypeGenerator typeGenerator,
        string outputDir,
        List<string> namespaces)
    {
        var generatedFiles = new List<string>();

        foreach (var group in loaded.Types.GroupBy(type => type.Namespace ?? string.Empty))
        {
            namespaces.Add(group.Key);

            var luaNamespace = new LuaNamespace
            {
                Name = group.Key,
                LuaTypes = group.Select(typeGenerator.GenerateFromReflection).ToList()
            };

            DeduplicateSharedClassFields(luaNamespace);
            LogDuplicateTypeNames(loaded.AssemblyName, luaNamespace);
            LuaDocValidator.Validate(new LuaFile { AssemblyName = loaded.AssemblyName, Namespace = luaNamespace });

            generatedFiles.Add(fileWriter.Write(
                new LuaFile { AssemblyName = loaded.AssemblyName, Namespace = luaNamespace },
                outputDir));
        }

        return generatedFiles;
    }

    private void LogDuplicateTypeNames(string assemblyName, LuaNamespace luaNamespace)
    {
        var duplicateNames = luaNamespace.LuaTypes
            .GroupBy(luaType => (Name: luaType.Name, Arity: GetGenericArity(luaType)))
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        foreach (var duplicate in duplicateNames)
        {
            logger.LogWarning(
                "Duplicate Lua type name in {AssemblyName}: {TypeName} (arity {Arity})",
                assemblyName,
                duplicate.Name,
                duplicate.Arity);
        }
    }

    internal static void DeduplicateSharedClassFields(LuaNamespace luaNamespace)
    {
        foreach (var group in luaNamespace.LuaTypes
                     .OfType<LuaClass>()
                     .GroupBy(luaClass => luaClass.Name, StringComparer.Ordinal))
        {
            if (group.Count() < 2)
            {
                continue;
            }

            HashSet<string> fieldNames = new(StringComparer.Ordinal);

            foreach (LuaClass luaClass in group)
            {
                luaClass.Fields.RemoveAll(field => !fieldNames.Add(field.Name));
            }
        }
    }

    private static int GetGenericArity(LuaType luaType) => luaType switch
    {
        LuaClass luaClass => luaClass.GenericParameters.Count,
        LuaDelegateAlias delegateAlias => delegateAlias.GenericParameters.Count,
        _ => 0
    };
}
