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

        List<AssemblyLoadResult.Success> loadedAssemblies = [];

        try
        {
            foreach (var assemblyOptions in config.Assemblies)
            {
                var result = _assemblyLoader.LoadAssembly(assemblyOptions);

                if (result is AssemblyLoadResult.Success success)
                {
                    loadedAssemblies.Add(success);
                }
            }

            var documentedTypeNames = loadedAssemblies
                .SelectMany(success => success.Types)
                .Select(TypeHelper.GetQualifiedTypeName)
                .ToHashSet(StringComparer.Ordinal);
            var collidingTypeNames = loadedAssemblies
                .SelectMany(success => success.Types)
                .GroupBy(TypeHelper.GetQualifiedTypeName, StringComparer.Ordinal)
                .Where(group => group.Select(GetGenericArity).Distinct().Count() > 1)
                .Select(group => group.Key)
                .ToHashSet(StringComparer.Ordinal);
            var externalTypes = new ExternalTypeRegistry(documentedTypeNames);

            foreach (var success in loadedAssemblies)
            {
                var typeMapper = new TypeMapper(externalTypes);
                var typeGenerator = new TypeGenerator(typeMapper, collidingTypeNames);

                await _fileWriter.WriteLuaFilesAsync(success.AssemblyName, success.Types, config.OutputDir, typeGenerator, cancellationToken);
            }

            await _fileWriter.WriteLuaGlobalAsync(config.OutputDir, externalTypes.GetStubs(), cancellationToken);
        }
        finally
        {
            foreach (var success in loadedAssemblies)
            {
                success.Dispose();
            }
        }
    }

    public IReadOnlyCollection<string> GetGeneratedFiles() => _fileWriter.GetGeneratedFiles();

    private static int GetGenericArity(Type type) =>
        type.IsEnum ? 0 : type.IsGenericType ? type.GetGenericArguments().Length : 0;
}
