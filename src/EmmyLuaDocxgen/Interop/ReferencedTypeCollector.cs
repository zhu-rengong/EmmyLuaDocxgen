using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class ReferencedTypeCollector
{
    private readonly Dictionary<string, List<string>> _types = new(StringComparer.Ordinal);

    public void Register(string name, IReadOnlyList<string> genericParameters)
    {
        if (_types.TryGetValue(name, out List<string>? existing))
        {
            if (existing.Count == 0 && genericParameters.Count > 0)
            {
                _types[name] = [.. genericParameters];
            }

            return;
        }

        _types[name] = [.. genericParameters];
    }

    public void Remove(string name) => _types.Remove(name);

    public IReadOnlyList<TypeModel> Build(IReadOnlySet<string> documentedNames)
    {
        List<TypeModel> models = [];

        foreach (var (name, genericParameters) in _types.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (documentedNames.Contains(name))
            {
                continue;
            }

            models.Add(new TypeModel
            {
                Name = name,
                Namespace = GetNamespace(name),
                Kind = TypeModelKind.Class,
                GenericParameters = genericParameters,
                IsPlaceholder = true
            });
        }

        return models;
    }

    private static string GetNamespace(string documentName)
    {
        string trimmed = documentName.StartsWith(TypeIdentity.RootName + ".", StringComparison.Ordinal)
            ? documentName[(TypeIdentity.RootName.Length + 1)..]
            : documentName;

        int lastDot = trimmed.LastIndexOf('.');

        return lastDot < 0 ? string.Empty : trimmed[..lastDot];
    }
}
