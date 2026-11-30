using EmmyLuaDocxgen.AssemblyLoading;
using EmmyLuaDocxgen.Configuration;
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

        Dictionary<string, bool> includeNonPublicByPath = new(StringComparer.OrdinalIgnoreCase);

        foreach (AssemblySpec spec in plan.Assemblies)
        {
            includeNonPublicByPath[AssemblyLoader.ResolvePath(spec.Path, baseDirectory)] = plan.IncludesNonPublic(spec);
        }

        List<LuaFileModel> files = [];
        HashSet<string> namespaces = new(StringComparer.Ordinal);
        HashSet<string> documentedNames = new(StringComparer.Ordinal);
        int typeCount = 0;
        int memberCount = 0;

        foreach (LoadedAssembly assembly in assemblies.Assemblies)
        {
            bool includeNonPublic = includeNonPublicByPath.GetValueOrDefault(assembly.Path, plan.IncludeNonPublic);

            TypeRefResolver resolver = new(cache, referenced);
            MemberCollector collector = new(resolver, restrictions, includeNonPublic);
            TypeContractBuilder builder = new(resolver, collector);

            logger.LogInformation(
                "Building contracts for {AssemblyName} ({TypeCount} types, includeNonPublic={IncludeNonPublic})",
                assembly.Name,
                assembly.Types.Count,
                includeNonPublic);

            List<TypeModel> models = [.. assembly.Types.Select(builder.Build)];

            foreach (TypeModel model in models)
            {
                documentedNames.Add(model.Name);
                memberCount += model.Members.Count;
            }

            typeCount += models.Count;
            DeduplicateSharedClassFields(models);

            foreach (var group in models.GroupBy(model => model.Namespace, StringComparer.Ordinal))
            {
                if (group.Key.Length > 0)
                {
                    namespaces.Add(group.Key);
                }

                files.Add(new LuaFileModel(assembly.Name, group.Key, [.. group]));
            }
        }

        IReadOnlyList<TypeModel> externalTypes = referenced.Build(documentedNames);

        ModelBuildResult result = new(
            files,
            new LuaGlobalModel([.. namespaces.Order(StringComparer.Ordinal)], externalTypes));

        IReadOnlyList<string> written = writer.Write(result, plan.OutputDir);

        logger.LogInformation(
            "Profile {Profile}: {AssemblyCount} assemblies, {TypeCount} types, {MemberCount} members, {PlaceholderCount} placeholders, {FileCount} files",
            plan.ProfileName,
            assemblies.Assemblies.Count,
            typeCount,
            memberCount,
            externalTypes.Count,
            written.Count);

        return new GenerationReport(written, typeCount, memberCount, externalTypes.Count);
    }

    private static void DeduplicateSharedClassFields(List<TypeModel> models)
    {
        foreach (var group in models
                     .Where(model => model.Kind == TypeModelKind.Class)
                     .GroupBy(model => model.Name, StringComparer.Ordinal))
        {
            if (group.Count() < 2)
            {
                continue;
            }

            HashSet<string> seen = new(StringComparer.Ordinal);

            foreach (TypeModel model in group)
            {
                List<MemberModel> kept = [];

                foreach (MemberModel member in model.Members)
                {
                    if (member is FieldModel && !seen.Add(member.Name))
                    {
                        continue;
                    }

                    kept.Add(member);
                }

                if (kept.Count != model.Members.Count)
                {
                    models[models.IndexOf(model)] = model with { Members = kept };
                }
            }
        }
    }
}

internal sealed record GenerationReport(
    IReadOnlyList<string> Files,
    int TypeCount,
    int MemberCount,
    int PlaceholderCount);
