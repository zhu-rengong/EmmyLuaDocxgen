using System.Collections.Frozen;

namespace EmmyLuaDocxgen.Interop;

internal sealed class RestrictionSet
{
    private static readonly FrozenDictionary<string, FrozenSet<string>> DefaultRemovals =
        new Dictionary<string, FrozenSet<string>>(StringComparer.Ordinal)
        {
            ["System.Xml.Linq.XDocument"] = new[] { "Load", "Save" }.ToFrozenSet(StringComparer.Ordinal),
            ["System.Xml.Linq.XElement"] = new[] { "Load", "Save" }.ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.ContentPackageManager"] =
                new[] { "UpdateContentPackageList", "ReloadContentPackage", "LoadVanillaFileList", "Init" }
                    .ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.ContentPackageManager+EnabledPackages"] =
                new[]
                {
                    "SetCore", "SetCoreEnumerable", "ReloadCore", "ReloadPackage", "EnableRegular", "SetRegular",
                    "SetRegularEnumerable", "DisableMods", "DisableRemovedMods", "RefreshUpdatedMods", "BackUp", "Restore"
                }.ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.ContentPackageManager+PackageSource"] =
                new[] { "SaveRegularMod", "SaveAndEnableRegularMod", "SwapPackage", "Refresh" }
                    .ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.ContentPackage"] =
                new[] { "TryRenameLocal", "TryDeleteLocal", "TryCreateLocalFromWorkshop" }
                    .ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.CorePackage"] =
                new[] { "TryRenameLocal", "TryDeleteLocal", "TryCreateLocalFromWorkshop" }
                    .ToFrozenSet(StringComparer.Ordinal),
            ["Barotrauma.RegularPackage"] =
                new[] { "TryRenameLocal", "TryDeleteLocal", "TryCreateLocalFromWorkshop" }
                    .ToFrozenSet(StringComparer.Ordinal)
        }.ToFrozenDictionary(StringComparer.Ordinal);

    private readonly Dictionary<string, HashSet<string>> _entries = new(StringComparer.Ordinal);

    public RestrictionSet(IEnumerable<MemberRemovalOptions>? removals)
    {
        foreach (var (typeFullName, members) in DefaultRemovals)
        {
            _entries[typeFullName] = new HashSet<string>(members, StringComparer.Ordinal);
        }

        if (removals is null)
        {
            return;
        }

        foreach (MemberRemovalOptions removal in removals)
        {
            if (!_entries.TryGetValue(removal.Type, out HashSet<string>? members))
            {
                members = new HashSet<string>(StringComparer.Ordinal);
                _entries[removal.Type] = members;
            }

            members.UnionWith(removal.Members);
        }
    }

    public bool IsMemberRemoved(Type type, string memberName)
    {
        for (Type? current = type; current is not null; current = current.BaseType)
        {
            if (_entries.TryGetValue(current.FullName ?? string.Empty, out HashSet<string>? members)
                && members.Contains(memberName))
            {
                return true;
            }
        }

        return false;
    }

    public IReadOnlyCollection<string> GetRemovedMembers(Type type) =>
        _entries.TryGetValue(type.FullName ?? string.Empty, out HashSet<string>? members)
            ? members
            : [];
}

internal sealed record MemberRemovalOptions(string Type, IReadOnlyList<string> Members);
