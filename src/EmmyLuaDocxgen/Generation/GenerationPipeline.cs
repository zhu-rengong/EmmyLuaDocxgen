using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Documentation;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Generation;

internal sealed class GenerationPipeline(
    AssemblyLoader loader,
    OutputWriter writer,
    ILogger<GenerationPipeline> logger)
{
    public GenerationReport Run(GenerationPlan plan, string baseDirectory)
    {
        RestrictionSet restrictions = new(plan.Removals);
        TypeRefCache cache = new();
        ReferencedTypeCollector referenced = new();

        using AssemblySet assemblies = loader.Load(plan, baseDirectory);

        Dictionary<string, AssemblySpec> specByPath = new(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, bool> includeNonPublicByPath = new(StringComparer.OrdinalIgnoreCase);

        foreach (AssemblySpec spec in plan.Assemblies)
        {
            string path = AssemblyLoader.ResolvePath(spec.Path, baseDirectory);
            specByPath[path] = spec;
            includeNonPublicByPath[path] = plan.IncludesNonPublic(spec);
        }

        Dictionary<string, TypeModel> byName = new(StringComparer.Ordinal);
        Dictionary<string, string> owner = new(StringComparer.Ordinal);
        Dictionary<string, List<string>> provenance = new(StringComparer.Ordinal);
        int memberCount = 0;

        foreach (LoadedAssembly assembly in assemblies.Assemblies)
        {
            bool includeNonPublic = includeNonPublicByPath.GetValueOrDefault(assembly.Path, plan.IncludeNonPublic);

            TypeRefResolver resolver = new(cache, referenced);
            XmlDocumentation documentation = XmlDocumentation.Load(assembly.Path, logger);
            MemberCollector collector = new(resolver, restrictions, includeNonPublic);
            TypeContractBuilder builder = new(resolver, collector, documentation);

            logger.LogInformation(
                "Building contracts for {AssemblyName} ({TypeCount} types, includeNonPublic={IncludeNonPublic})",
                assembly.Name,
                assembly.Types.Count,
                includeNonPublic);

            foreach (Type type in assembly.Types)
            {
                TypeModel contract = builder.Build(type);

                if (owner.TryGetValue(contract.Name, out string? existingOwner))
                {
                    if (existingOwner != assembly.Name)
                    {
                        logger.LogDebug(
                            "Type {TypeName} already documented from {Owner}; skipping duplicate in {AssemblyName}",
                            contract.Name,
                            existingOwner,
                            assembly.Name);

                        continue;
                    }
                }
                else
                {
                    owner[contract.Name] = assembly.Name;
                }

                byName[contract.Name] = contract;
                memberCount += contract.Members.Count;

                if (!provenance.TryGetValue(contract.Name, out List<string>? assemblyNames))
                {
                    assemblyNames = [];
                    provenance[contract.Name] = assemblyNames;
                }

                if (!assemblyNames.Contains(assembly.Name, StringComparer.Ordinal))
                {
                    assemblyNames.Add(assembly.Name);
                }
            }
        }

        IReadOnlyList<TypeModel> externalTypes =
            referenced.Build(new HashSet<string>(byName.Keys, StringComparer.Ordinal));

        List<LuaFileModel> files = BuildFiles(byName, provenance);

        HashSet<string> namespaces = new(
            files.Where(file => file.Namespace.Length > 0).Select(file => file.Namespace),
            StringComparer.Ordinal);

        ModelBuildResult result = new(
            files,
            new LuaGlobalModel([.. namespaces.Order(StringComparer.Ordinal)], externalTypes));

        IReadOnlyList<string> written = writer.Write(result, plan.OutputDir);

        logger.LogInformation(
            "Profile {Profile}: {AssemblyCount} assemblies, {TypeCount} types, {MemberCount} members, {PlaceholderCount} placeholders, {FileCount} files",
            plan.ProfileName,
            assemblies.Assemblies.Count,
            byName.Count,
            memberCount,
            externalTypes.Count,
            written.Count);

        return new GenerationReport(written, byName.Count, memberCount, externalTypes.Count);
    }

    private static List<LuaFileModel> BuildFiles(
        Dictionary<string, TypeModel> byName,
        Dictionary<string, List<string>> provenance)
    {
        List<LuaFileModel> files = [];

        foreach (var group in byName.Values
                     .GroupBy(type => type.Namespace, StringComparer.Ordinal)
                     .OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            List<TypeModel> types = [.. group.OrderBy(type => type.Name, StringComparer.Ordinal)];
            List<string> fileProvenance = [];

            foreach (TypeModel type in types)
            {
                if (!provenance.TryGetValue(type.Name, out List<string>? assemblyNames))
                {
                    continue;
                }

                foreach (string assemblyName in assemblyNames)
                {
                    if (!fileProvenance.Contains(assemblyName, StringComparer.Ordinal))
                    {
                        fileProvenance.Add(assemblyName);
                    }
                }
            }

            files.Add(new LuaFileModel(group.Key, types, fileProvenance));
        }

        return files;
    }
}

internal sealed record GenerationReport(
    IReadOnlyList<string> Files,
    int TypeCount,
    int MemberCount,
    int PlaceholderCount);
