using System.Collections.Concurrent;
using System.Reflection;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Output;

internal sealed class LuaFileWriter
{
    private readonly ConcurrentBag<string> _generatedFiles = new();
    private readonly List<string> _namespaces = new(1024);
    private readonly ILogger<LuaFileWriter> _logger;

    public LuaFileWriter(ILogger<LuaFileWriter> logger)
    {
        _logger = logger;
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

        var relativePath = string.IsNullOrEmpty(namespaceName) ? "-" : namespaceName.Replace('.', '/');
        var outputPath = Path.Combine(outputDir, assemblyName, $"{relativePath}.lua");
        var outputDirectory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        _logger.LogInformation("Generating: {OutputPath}", outputPath);
        await File.WriteAllTextAsync(outputPath, luaFile.Generate(), cancellationToken);
        _generatedFiles.Add(outputPath);
    }

    public async Task WriteLuaGlobalAsync(string outputDir, CancellationToken cancellationToken = default)
    {
        var luaGlobal = new LuaGlobal
        {
            Namespaces = _namespaces
        };

        var outputPath = Path.Combine(outputDir, "global.lua");
        var outputDirectory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        _logger.LogInformation("Generating: {OutputPath}", outputPath);
        await File.WriteAllTextAsync(outputPath, luaGlobal.Generate(), cancellationToken);
        _generatedFiles.Add(outputPath);
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _generatedFiles;
}
