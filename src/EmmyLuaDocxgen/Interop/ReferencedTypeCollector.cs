using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class ReferencedTypeCollector
{
    private readonly Dictionary<(string Name, int Arity), List<string>> _types = [];

    public void Register(string name, IReadOnlyList<string> genericParameters)
    {
        _types.TryAdd((name, genericParameters.Count), [.. genericParameters]);
    }

    public void Remove(string name)
    {
        foreach ((string Name, int Arity) key in _types.Keys
                     .Where(key => key.Name == name)
                     .ToList())
        {
            _types.Remove(key);
        }
    }

    public IReadOnlyList<TypeModel> Build(IReadOnlySet<string> documentedNames)
    {
        List<TypeModel> models = [];

        foreach (var entry in _types
                     .OrderBy(entry => entry.Key.Name, StringComparer.Ordinal)
                     .ThenBy(entry => entry.Key.Arity))
        {
            if (documentedNames.Contains(entry.Key.Name))
            {
                continue;
            }

            models.Add(new TypeModel
            {
                Name = entry.Key.Name,
                Namespace = GetNamespace(entry.Key.Name),
                Kind = TypeModelKind.Class,
                GenericParameters = [.. entry.Value.Select(name => new GenericParameterModel(name, null))],
                IsPlaceholder = true
            });
        }

        return models;
    }

    private static string GetNamespace(string documentName)
    {
        int lastDot = documentName.LastIndexOf('.');

        return lastDot < 0 ? string.Empty : documentName[..lastDot];
    }
}
