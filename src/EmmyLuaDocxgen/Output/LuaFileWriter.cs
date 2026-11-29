using System.Collections.Concurrent;
using System.Reflection;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;
using EmmyLuaDocxgen.Lua.Validation;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Output;

internal sealed class LuaFileWriter
{
    private readonly ConcurrentBag<string> _generatedFiles = new();
    private readonly List<string> _namespaces = new(1024);
    private readonly ILogger<LuaFileWriter> _logger;
    private readonly LuaSourcePrinter _sourcePrinter;

    public LuaFileWriter(ILogger<LuaFileWriter> logger, LuaSourcePrinter sourcePrinter)
    {
        _logger = logger;
        _sourcePrinter = sourcePrinter;
    }

    public async Task WriteLuaFilesAsync(
        string assemblyName,
        List<Type> types,
        string outputDir,
        TypeGenerator typeGenerator,
        CancellationToken cancellationToken = default)
    {
        var typesByNamespace = types.GroupBy(type => type.Namespace ?? string.Empty);

        var writeTasks = new List<Task>();

        foreach (var group in typesByNamespace)
        {
            var namespaceName = group.Key;
            var typeList = group.ToList();
            _namespaces.Add(namespaceName);

            writeTasks.Add(WriteLuaFileAsync(assemblyName, namespaceName, typeList, outputDir, typeGenerator, cancellationToken));
        }

        await Task.WhenAll(writeTasks);
    }

    private async Task WriteLuaFileAsync(
        string assemblyName,
        string namespaceName,
        List<Type> types,
        string outputDir,
        TypeGenerator typeGenerator,
        CancellationToken cancellationToken)
    {
        var luaFile = new LuaFile
        {
            AssemblyName = assemblyName,
            Namespace = new LuaNamespace
            {
                Name = namespaceName,
                LuaTypes = types.Select(typeGenerator.GenerateFromReflection).ToList()
            }
        };

        DeduplicateSharedClassFields(luaFile.Namespace);
        LuaDocValidator.Validate(luaFile);
        LogDuplicateTypeNames(luaFile);

        var relativePath = string.IsNullOrEmpty(namespaceName) ? "-" : namespaceName.Replace('.', '/');
        var outputPath = Path.Combine(outputDir, assemblyName, $"{relativePath}.lua");
        var outputDirectory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        _logger.LogInformation("Generating: {OutputPath}", outputPath);
        await File.WriteAllTextAsync(outputPath, _sourcePrinter.PrintFile(luaFile), cancellationToken);
        _generatedFiles.Add(outputPath);
    }

    public async Task WriteLuaGlobalAsync(
        string outputDir,
        IReadOnlyList<LuaClassStub> externalTypes,
        CancellationToken cancellationToken = default)
    {
        var luaGlobal = new LuaGlobal
        {
            Namespaces = _namespaces,
            ExternalTypes = [.. externalTypes]
        };

        LuaDocValidator.Validate(luaGlobal);

        var outputPath = Path.Combine(outputDir, "global.lua");
        var outputDirectory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        _logger.LogInformation("Generating: {OutputPath}", outputPath);
        await File.WriteAllTextAsync(outputPath, _sourcePrinter.PrintGlobal(luaGlobal), cancellationToken);
        _generatedFiles.Add(outputPath);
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

            foreach (var luaClass in group)
            {
                luaClass.Fields.RemoveAll(field => !fieldNames.Add(field.Name));
            }
        }
    }

    private void LogDuplicateTypeNames(LuaFile luaFile)
    {
        var duplicateNames = luaFile.Namespace.LuaTypes
            .GroupBy(luaType => (Name: luaType.Name, Arity: GetGenericArity(luaType)))
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        foreach (var duplicate in duplicateNames)
        {
            _logger.LogWarning(
                "Duplicate Lua type name: {TypeName} (arity {Arity})",
                duplicate.Name,
                duplicate.Arity);
        }
    }

    private static int GetGenericArity(LuaType luaType) => luaType switch
    {
        LuaClass luaClass => luaClass.GenericParameters.Count,
        LuaDelegateAlias delegateAlias => delegateAlias.GenericParameters.Count,
        _ => 0
    };

    public IReadOnlyCollection<string> GetGeneratedFiles() => _generatedFiles;
}
