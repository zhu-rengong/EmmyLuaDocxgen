using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Logging;
using EmmyLuaDocxgen.Output;

namespace EmmyLuaDocxgen.Generation;

internal sealed class DocumentationGenerator
{
    private readonly AssemblyLoader _assemblyLoader;
    private readonly LuaFileWriter _fileWriter;

    public DocumentationGenerator(ILogger logger)
    {
        TypeMapper = new TypeMapper(this);
        TypeGenerator = new TypeGenerator(this);
        _assemblyLoader = new AssemblyLoader(logger, TypeMapper);
        _fileWriter = new LuaFileWriter(logger);
    }

    public TypeMapper TypeMapper { get; }

    public TypeGenerator TypeGenerator { get; }

    public async Task GenerateAsync(GeneratorOptions config)
    {
        Directory.CreateDirectory(config.OutputDir);

        foreach (var assemblyOptions in config.Assemblies)
        {
            var result = _assemblyLoader.LoadAssembly(assemblyOptions);

            if (result is AssemblyLoadResult.Success success)
            {
                await _fileWriter.WriteLuaFilesAsync(success.AssemblyName, success.Types, config.OutputDir, TypeGenerator);
            }
        }

        await _fileWriter.WriteLuaGlobalAsync(config.OutputDir);
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _fileWriter.GetGeneratedFiles();
}
