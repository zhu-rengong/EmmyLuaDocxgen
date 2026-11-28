using System.Collections;
using System.Collections.Immutable;
using System.Reflection;
using System.Text;

namespace EmmyLuaDocxgen;

internal enum LuaTypePrecedence
{
    Function,
    Union,
    Array,
    Atom
}

internal sealed class TypeMapper
{
    public const string Void = "";

    private static readonly Dictionary<Type, string> _luaCompatibleTypes = new()
    {
        [typeof(object)] = "userdata",
        [typeof(bool)] = "boolean",
        [typeof(sbyte)] = "integer",
        [typeof(short)] = "integer",
        [typeof(int)] = "integer",
        [typeof(long)] = "integer",
        [typeof(byte)] = "integer",
        [typeof(ushort)] = "integer",
        [typeof(uint)] = "integer",
        [typeof(ulong)] = "integer",
        [typeof(float)] = "number",
        [typeof(double)] = "number",
        [typeof(decimal)] = "number",
        [typeof(char)] = "string",
        [typeof(string)] = "string",
        [typeof(System.Text.StringBuilder)] = "string",
        [typeof(nint)] = "integer",
        [typeof(nuint)] = "integer",
        [typeof(IntPtr)] = "integer",
        [typeof(UIntPtr)] = "integer"
    };

    public static ImmutableDictionary<Type, string> LuaCompatibleTypes => _luaCompatibleTypes.ToImmutableDictionary();

    public sealed record MapResult(string Name, LuaTypePrecedence Precedence);

    private readonly Dictionary<Type, MapResult> _mapCache = new();
    private readonly Dictionary<Type, string> _qualifiedNameCache = new();
    private readonly DocumentationGenerator _docxgen;

    public TypeMapper(DocumentationGenerator docxgen)
    {
        _docxgen = docxgen;
    }

    public string MapToLuaType(Type type, LuaTypePrecedence minimumPrecedence = LuaTypePrecedence.Function)
    {
        MapResult result = Map(type);

        return result.Precedence < minimumPrecedence ? $"({result.Name})" : result.Name;
    }

    public string GetQualifiedTypeName(Type type)
    {
        if (_qualifiedNameCache.TryGetValue(type, out var cachedName))
        {
            return cachedName;
        }

        return _qualifiedNameCache[type] = type.IsGenericType
            ? "userdata"
            : GetQualifiedTypeNameInternal(type);
    }

    private MapResult Map(Type type)
    {
        if (!_mapCache.TryGetValue(type, out MapResult? result))
        {
            result = MapTypeInternal(type);
            _mapCache[type] = result;
        }

        return result;
    }

    private static string GetQualifiedTypeNameInternal(Type type)
    {
        var typeInfo = type.GetTypeInfo();
        List<string> names = new(8);

        if (typeInfo.Namespace is string ns)
        {
            names.AddRange(ns.Split('.'));
        }

        Type? decl = typeInfo.DeclaringType;
        Stack<Type> types = [];
        while (decl != null)
        {
            types.Push(decl);
            decl = decl.DeclaringType;
        }
        while (types.Count > 0)
        {
            decl = types.Pop();
            names.Add(decl.Name);
        }

        names.Add(typeInfo.Name);

        return string.Join('.', names);
    }

    private MapResult MapTypeInternal(Type type)
    {
        if (type == typeof(void))
        {
            return new(Void, LuaTypePrecedence.Atom);
        }

        if (type.IsGenericMethodParameter)
        {
            return new(type.Name, LuaTypePrecedence.Atom);
        }

        if (type.IsEnum)
        {
            return new(GetQualifiedTypeName(type), LuaTypePrecedence.Atom);
        }

        if (type.IsArray)
        {
            return new($"{MapToLuaType(type.GetElementType()!, LuaTypePrecedence.Array)}[]", LuaTypePrecedence.Array);
        }

        if (type.IsByRef)
        {
            return Map(type.GetElementType()!);
        }

        if (TypeHelper.IsDelegateType(type))
        {
            var invokeMethod = type.GetMethod("Invoke");
            List<LuaParameter>? parameters;
            string? returnType;
            if (invokeMethod != null)
            {
                parameters = _docxgen.TypeGenerator.GenerateParameters(invokeMethod, considerOpPrec: true);
                returnType = MapToLuaType(invokeMethod.ReturnType, LuaTypePrecedence.Atom);
            }
            else
            {
                parameters = [];
                returnType = MapToLuaType(typeof(void));
            }

            var paramStr = LuaCallable.GenerateParameterList(parameters, forAnnotation: true);
            var returnStr = returnType == Void ? "" : $": {returnType}";
            return new($"fun({paramStr}){returnStr}", LuaTypePrecedence.Function);
        }

        if (Nullable.GetUnderlyingType(type) is Type underlyingType)
        {
            return new($"{MapToLuaType(underlyingType, LuaTypePrecedence.Union)}|nil", LuaTypePrecedence.Union);
        }

        if (_luaCompatibleTypes.TryGetValue(type, out string? compatibleTypeName))
        {
            return new(compatibleTypeName, LuaTypePrecedence.Atom);
        }

        string qualifiedName = GetQualifiedTypeName(type);
        if (qualifiedName != "userdata")
        {
            return new(qualifiedName, LuaTypePrecedence.Atom);
        }

        CompositeType compositeType = new(8);
        compositeType.AddPart(qualifiedName, LuaTypePrecedence.Atom);
        compositeType.AddPartsByCollectingFrom(type, this);

        return compositeType.GetMapResult();
    }
}

internal sealed class CompositeType
{
    public sealed record Part(string Name, LuaTypePrecedence Precedence);

    private readonly List<Part> _parts;

    public CompositeType(int capacity)
    {
        _parts = new(capacity);
    }

    public void AddPart(string name, LuaTypePrecedence precedence)
    {
        _parts.Add(new(name, precedence));
    }

    public string StringRepresentation => _parts.Count > 1
        ? string.Join(" | ", _parts.Select(t => t.Precedence < LuaTypePrecedence.Union ? $"({t.Name})" : t.Name))
        : (_parts.Count == 1 ? _parts[0].Name : string.Empty);

    public int Count => _parts.Count;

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
        foreach (var iterT in type.GetInheritanceHierarchy())
        {
            foreach (var propertyInfo in iterT.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (propertyInfo.GetIndexParameters() is { Length: 1 } indexParams)
                {
                    string key = typeMapper.MapToLuaType(indexParams[0].ParameterType);
                    if (ignoredIndexers.Contains(key)) { continue; }
                    ignoredIndexers.Add(key);
                    string value = typeMapper.MapToLuaType(propertyInfo.PropertyType, LuaTypePrecedence.Union);
                    AddPart($"{{ [{key}]: {value} }}", LuaTypePrecedence.Atom);
                }
            }
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerable<>), out var implIEnumerable))
        {
            AddPart($"fun(): {typeMapper.MapToLuaType(implIEnumerable.GetGenericArguments()[0], LuaTypePrecedence.Atom)}", LuaTypePrecedence.Function);
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerator<>), out var implIEnumerator))
        {
            AddPart($"fun(): {typeMapper.MapToLuaType(implIEnumerator.GetGenericArguments()[0], LuaTypePrecedence.Atom)}", LuaTypePrecedence.Function);
        }
    }
}
