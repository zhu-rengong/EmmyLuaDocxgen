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

        LuaDocValidator.Validate(luaFile);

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

    public async Task WriteLuaGlobalAsync(string outputDir, CancellationToken cancellationToken = default)
    {
        var luaGlobal = new LuaGlobal
        {
            Namespaces = _namespaces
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

    public IReadOnlyCollection<string> GetGeneratedFiles() => _generatedFiles;
}
