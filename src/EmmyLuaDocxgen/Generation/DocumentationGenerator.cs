using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Output;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Generation;

internal sealed class DocumentationGenerator
{
    private readonly AssemblyLoader _assemblyLoader;
    private readonly LuaFileWriter _fileWriter;

    public DocumentationGenerator(ILogger<AssemblyLoader> assemblyLogger, ILogger<LuaFileWriter> fileWriterLogger)
    {
        TypeMapper = new TypeMapper(this);
        TypeGenerator = new TypeGenerator(this);
        _assemblyLoader = new AssemblyLoader(assemblyLogger, TypeMapper);
        _fileWriter = new LuaFileWriter(fileWriterLogger);
    }

    public TypeMapper TypeMapper { get; }

    public TypeGenerator TypeGenerator { get; }

    public async Task GenerateAsync(GeneratorOptions config, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(config.OutputDir);

        foreach (var assemblyOptions in config.Assemblies)
        {
            var result = _assemblyLoader.LoadAssembly(assemblyOptions);

            if (result is AssemblyLoadResult.Success success)
            {
                await _fileWriter.WriteLuaFilesAsync(success.AssemblyName, success.Types, config.OutputDir, TypeGenerator, cancellationToken);
            }
        }

        await _fileWriter.WriteLuaGlobalAsync(config.OutputDir, cancellationToken);
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _fileWriter.GetGeneratedFiles();
}
