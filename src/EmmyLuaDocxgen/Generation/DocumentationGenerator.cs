using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Output;

namespace EmmyLuaDocxgen.Generation;

internal sealed class DocumentationGenerator
{
    private readonly AssemblyLoader _assemblyLoader;
    private readonly LuaFileWriter _fileWriter;

    public DocumentationGenerator(AssemblyLoader assemblyLoader, LuaFileWriter fileWriter)
    {
        _assemblyLoader = assemblyLoader;
        _fileWriter = fileWriter;
    }

    public async Task GenerateAsync(GeneratorOptions config, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(config.OutputDir);

        List<(AssemblyLoadResult.Success Success, AssemblyOptions Options)> loadedAssemblies = [];
        List<string> referencePaths = config.Assemblies
            .Select(assembly => AssemblyLoader.ResolveAssemblyPath(assembly.Path))
            .ToList();

        try
        {
            foreach (var assemblyOptions in config.Assemblies)
            {
                var result = _assemblyLoader.LoadAssembly(assemblyOptions, referencePaths);

                if (result is AssemblyLoadResult.Success success)
                {
                    loadedAssemblies.Add((success, assemblyOptions));
                }
            }

            var documentedTypeNames = loadedAssemblies
                .SelectMany(loaded => loaded.Success.Types)
                .Select(TypeHelper.GetQualifiedTypeName)
                .ToHashSet(StringComparer.Ordinal);
            var externalTypes = new ExternalTypeRegistry(documentedTypeNames);

            foreach (var (success, options) in loadedAssemblies)
            {
                var typeMapper = new TypeMapper(externalTypes);
                var typeGenerator = new TypeGenerator(typeMapper, options.IncludeNonPublic);

                await _fileWriter.WriteLuaFilesAsync(success.AssemblyName, success.Types, config.OutputDir, typeGenerator, cancellationToken);
            }

            await _fileWriter.WriteLuaGlobalAsync(config.OutputDir, externalTypes.GetStubs(), cancellationToken);
        }
        finally
        {
            foreach (var (success, _) in loadedAssemblies)
            {
                success.Dispose();
            }
        }
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _fileWriter.GetGeneratedFiles();
}
