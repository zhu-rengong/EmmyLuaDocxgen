using System.Collections.Frozen;
using System.Text.Json;
using EmmyLuaDocxgen.Interop;

namespace EmmyLuaDocxgen.Configuration;

internal sealed record AssemblySpec(
    string Path,
    IReadOnlyList<string> Types,
    bool? IncludeNonPublic);

internal sealed record GenerationPlan(
    IReadOnlyList<AssemblySpec> Assemblies,
    bool IncludeNonPublic,
    string OutputDir,
    string ProfileName,
    IReadOnlyList<MemberRemovalOptions> Removals)
{
    public bool IncludesNonPublic(AssemblySpec spec) => spec.IncludeNonPublic ?? IncludeNonPublic;
}

internal sealed class ConfigurationException(string message) : Exception(message);

internal sealed record ConfigurationDocument(
    FrozenDictionary<string, string> Sources,
    FrozenDictionary<string, GroupDefinition> AssemblyGroups,
    FrozenDictionary<string, ProfileDefinition> Profiles);

internal sealed record GroupDefinition(
    bool? IncludeNonPublic,
    IReadOnlyList<AssemblySpec> Assemblies);

internal sealed record ProfileDefinition(
    string Name,
    string? Extends,
    bool? IncludeNonPublic,
    string? OutputDir,
    IReadOnlyList<string> AssemblyGroups,
    IReadOnlyList<AssemblySpec> Assemblies,
    IReadOnlyList<MemberRemovalOptions> Removals);

internal static class ConfigurationLoader
{
    private static readonly JsonDocumentOptions JsonOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static ConfigurationDocument Load(string path)
    {
        string fullPath = Path.GetFullPath(path);

        if (!File.Exists(fullPath))
        {
            throw new ConfigurationException($"Configuration file not found: {fullPath}");
        }

        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(fullPath), JsonOptions);
        JsonElement root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new ConfigurationException("Configuration root must be a JSON object.");
        }

        Dictionary<string, string> sources = new(StringComparer.Ordinal);
        Dictionary<string, GroupDefinition> groups = new(StringComparer.Ordinal);
        Dictionary<string, ProfileDefinition> profiles = new(StringComparer.Ordinal);

        if (root.TryGetProperty("sources", out JsonElement sourcesElement))
        {
            foreach (JsonProperty property in sourcesElement.EnumerateObject())
            {
                sources[property.Name] = property.Value.GetString()
                    ?? throw new ConfigurationException($"Source '{property.Name}' must be a string.");
            }
        }

        if (root.TryGetProperty("assemblyGroups", out JsonElement groupsElement))
        {
            foreach (JsonProperty property in groupsElement.EnumerateObject())
            {
                groups[property.Name] = new GroupDefinition(
                    ReadOptionalBool(property.Value, "includeNonPublic"),
                    ReadAssemblies(property.Value));
            }
        }

        if (root.TryGetProperty("profiles", out JsonElement profilesElement))
        {
            foreach (JsonProperty property in profilesElement.EnumerateObject())
            {
                profiles[property.Name] = new ProfileDefinition(
                    property.Name,
                    ReadOptionalString(property.Value, "extends"),
                    ReadOptionalBool(property.Value, "includeNonPublic"),
                    ReadOptionalString(property.Value, "outputDir"),
                    ReadStringArray(property.Value, "assemblyGroups"),
                    ReadAssemblies(property.Value),
                    ReadRemovals(property.Value));
            }
        }

        if (profiles.Count == 0)
        {
            throw new ConfigurationException("At least one entry in 'profiles' is required.");
        }

        return new ConfigurationDocument(
            sources.ToFrozenDictionary(StringComparer.Ordinal),
            groups.ToFrozenDictionary(StringComparer.Ordinal),
            profiles.ToFrozenDictionary(StringComparer.Ordinal));
    }

    public static GenerationPlan Resolve(
        ConfigurationDocument document,
        string? profileName,
        string? outputOverride)
    {
        string name = ResolveProfileName(document, profileName);
        List<ProfileDefinition> chain = ResolveChain(document, name);

        HashSet<string> groupNames = new(StringComparer.Ordinal);
        List<AssemblySpec> assembles = [];
        bool? includeNonPublic = null;
        string? outputDir = null;
        List<MemberRemovalOptions> removals = [];

        foreach (ProfileDefinition profile in chain)
        {
            foreach (string group in profile.AssemblyGroups)
            {
                if (!groupNames.Add(group))
                {
                    continue;
                }

                if (!document.AssemblyGroups.TryGetValue(group, out GroupDefinition? definition))
                {
                    throw new ConfigurationException(
                        $"Profile '{profile.Name}' references undefined assembly group '{group}'.");
                }

                includeNonPublic ??= definition.IncludeNonPublic;
                assembles.AddRange(definition.Assemblies);
            }

            includeNonPublic ??= profile.IncludeNonPublic;

            if (!string.IsNullOrWhiteSpace(profile.OutputDir))
            {
                outputDir = profile.OutputDir;
            }

            assembles.AddRange(profile.Assemblies);
            removals.AddRange(profile.Removals);
        }

        if (assembles.Count == 0)
        {
            throw new ConfigurationException($"Profile '{name}' resolves to zero assemblies.");
        }

        if (string.IsNullOrWhiteSpace(outputOverride))
        {
            outputDir ??= "output";
            outputDir = Interpolate(outputDir, document.Sources, $"profile '{name}' outputDir");
        }
        else
        {
            outputDir = Path.GetFullPath(outputOverride);
        }

        List<AssemblySpec> resolved = [];

        foreach (AssemblySpec spec in assembles)
        {
            if (string.IsNullOrWhiteSpace(spec.Path))
            {
                throw new ConfigurationException($"Profile '{name}' contains an assembly without a path.");
            }

            if (spec.Types.Count == 0)
            {
                throw new ConfigurationException($"Assembly '{spec.Path}' must declare at least one type filter.");
            }

            string path = spec.Path.StartsWith("runtime:", StringComparison.OrdinalIgnoreCase)
                ? spec.Path
                : Interpolate(spec.Path, document.Sources, $"assembly '{spec.Path}'");

            resolved.Add(spec with { Path = path });
        }

        return new GenerationPlan(
            resolved,
            includeNonPublic ?? true,
            outputDir!,
            name,
            removals);
    }

    public static IReadOnlyList<string> ListProfiles(ConfigurationDocument document) =>
        [.. document.Profiles.Keys.Order(StringComparer.Ordinal)];

    private static string ResolveProfileName(ConfigurationDocument document, string? profileName)
    {
        if (!string.IsNullOrWhiteSpace(profileName))
        {
            if (!document.Profiles.ContainsKey(profileName))
            {
                throw new ConfigurationException($"Profile '{profileName}' is not defined.");
            }

            return profileName;
        }

        if (document.Profiles.Count == 1)
        {
            return document.Profiles.Keys.First();
        }

        string preferred = "default";

        if (document.Profiles.ContainsKey(preferred))
        {
            return preferred;
        }

        throw new ConfigurationException(
            $"Multiple profiles are defined; specify one with --profile ({string.Join(", ", ListProfiles(document))}).");
    }

    private static List<ProfileDefinition> ResolveChain(ConfigurationDocument document, string name)
    {
        List<ProfileDefinition> chain = [];
        HashSet<string> visited = new(StringComparer.Ordinal);
        string? current = name;

        while (current is not null)
        {
            if (!visited.Add(current))
            {
                throw new ConfigurationException($"Profile inheritance cycle detected at '{current}'.");
            }

            if (!document.Profiles.TryGetValue(current, out ProfileDefinition? profile))
            {
                throw new ConfigurationException($"Profile '{current}' is not defined.");
            }

            chain.Add(profile);
            current = profile.Extends;
        }

        chain.Reverse();

        return chain;
    }

    private static string Interpolate(string value, FrozenDictionary<string, string> sources, string context)
    {
        int start = value.IndexOf("${", StringComparison.Ordinal);

        if (start < 0)
        {
            return value;
        }

        System.Text.StringBuilder builder = new(value.Length + 32);
        int cursor = 0;

        while (start >= 0)
        {
            builder.Append(value, cursor, start - cursor);

            int end = value.IndexOf('}', start);

            if (end < 0)
            {
                throw new ConfigurationException($"Unterminated variable in {context}: '{value}'.");
            }

            string key = value[(start + 2)..end];

            if (!sources.TryGetValue(key, out string? replacement))
            {
                throw new ConfigurationException($"Undefined source '{key}' referenced by {context}.");
            }

            builder.Append(replacement);
            cursor = end + 1;
            start = value.IndexOf("${", cursor, StringComparison.Ordinal);
        }

        builder.Append(value, cursor, value.Length - cursor);

        return builder.ToString();
    }

    private static string? ReadOptionalString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool? ReadOptionalBool(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out JsonElement value)
        && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : null;

    private static IReadOnlyList<string> ReadStringArray(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out JsonElement value) || value.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        List<string> result = [];

        foreach (JsonElement item in value.EnumerateArray())
        {
            if (item.GetString() is string text && !string.IsNullOrWhiteSpace(text))
            {
                result.Add(text);
            }
        }

        return result;
    }

    private static IReadOnlyList<AssemblySpec> ReadAssemblies(JsonElement element)
    {
        if (!element.TryGetProperty("assemblies", out JsonElement value) || value.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        List<AssemblySpec> result = [];

        foreach (JsonElement item in value.EnumerateArray())
        {
            result.Add(new AssemblySpec(
                ReadOptionalString(item, "path") ?? string.Empty,
                ReadStringArray(item, "types"),
                ReadOptionalBool(item, "includeNonPublic")));
        }

        return result;
    }

    private static IReadOnlyList<MemberRemovalOptions> ReadRemovals(JsonElement element)
    {
        if (!element.TryGetProperty("removedMembers", out JsonElement value) || value.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        List<MemberRemovalOptions> result = [];

        foreach (JsonElement item in value.EnumerateArray())
        {
            string? type = ReadOptionalString(item, "type");

            if (type is null)
            {
                continue;
            }

            result.Add(new MemberRemovalOptions(type, ReadStringArray(item, "members")));
        }

        return result;
    }
}
