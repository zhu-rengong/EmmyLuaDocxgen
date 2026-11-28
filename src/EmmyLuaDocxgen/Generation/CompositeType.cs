using System.Reflection;

namespace EmmyLuaDocxgen.Generation;

internal sealed class CompositeType
{
    private readonly List<Part> _parts;

    public CompositeType(int capacity)
    {
        _parts = new(capacity);
    }

    public sealed record Part(string Name, LuaTypePrecedence Precedence);

    public string StringRepresentation => _parts.Count > 1
        ? string.Join(" | ", _parts.Select(part => part.Precedence < LuaTypePrecedence.Union ? $"({part.Name})" : part.Name))
        : (_parts.Count == 1 ? _parts[0].Name : string.Empty);

    public int Count => _parts.Count;

    public void AddPart(string name, LuaTypePrecedence precedence)
    {
        _parts.Add(new(name, precedence));
    }

    public TypeMapper.MapResult GetMapResult() => _parts.Count switch
    {
        0 => new(string.Empty, LuaTypePrecedence.Atom),
        1 => new(_parts[0].Name, _parts[0].Precedence),
        _ => new(StringRepresentation, LuaTypePrecedence.Union)
    };

    public void AddPartsByCollectingFrom(Type type, TypeMapper typeMapper)
    {
        if (TypeMapper.LuaCompatibleTypes.TryGetValue(type, out var compatibleTypeName))
        {
            AddPart(compatibleTypeName, LuaTypePrecedence.Atom);
        }

        HashSet<string> ignoredIndexers = [];
        foreach (var inheritedType in TypeHelper.GetInheritanceHierarchy(type))
        {
            foreach (var property in inheritedType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters() is { Length: 1 } indexParameters)
                {
                    string key = typeMapper.MapToLuaType(indexParameters[0].ParameterType);
                    if (ignoredIndexers.Contains(key))
                    {
                        continue;
                    }

                    ignoredIndexers.Add(key);
                    string value = typeMapper.MapToLuaType(property.PropertyType, LuaTypePrecedence.Union);
                    AddPart($"{{ [{key}]: {value} }}", LuaTypePrecedence.Atom);
                }
            }
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerable<>), out var enumerableImplementation))
        {
            AddPart($"fun(): {typeMapper.MapToLuaType(enumerableImplementation.GetGenericArguments()[0], LuaTypePrecedence.Atom)}", LuaTypePrecedence.Function);
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerator<>), out var enumeratorImplementation))
        {
            AddPart($"fun(): {typeMapper.MapToLuaType(enumeratorImplementation.GetGenericArguments()[0], LuaTypePrecedence.Atom)}", LuaTypePrecedence.Function);
        }
    }
}
