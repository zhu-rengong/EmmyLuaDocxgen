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
        _assemblyLoader = new AssemblyLoader(assemblyLogger);
        _fileWriter = new LuaFileWriter(fileWriterLogger);
    }

    public async Task GenerateAsync(GeneratorOptions config, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(config.OutputDir);

        foreach (var assemblyOptions in config.Assemblies)
        {
            var result = _assemblyLoader.LoadAssembly(assemblyOptions);

            if (result is not AssemblyLoadResult.Success success)
            {
                continue;
            }

            using (success)
            {
                var typeMapper = new TypeMapper();
                var typeGenerator = new TypeGenerator(typeMapper);

                await _fileWriter.WriteLuaFilesAsync(success.AssemblyName, success.Types, config.OutputDir, typeGenerator, cancellationToken);
            }
        }

        await _fileWriter.WriteLuaGlobalAsync(config.OutputDir, cancellationToken);
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _fileWriter.GetGeneratedFiles();
}
