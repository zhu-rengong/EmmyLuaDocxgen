using System.Collections;
using System.Collections.Immutable;
using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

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

    private static readonly Dictionary<Type, string> LuaCompatibleTypeNames = new()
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

    public static ImmutableDictionary<Type, string> LuaCompatibleTypes => LuaCompatibleTypeNames.ToImmutableDictionary();

    private readonly Dictionary<Type, MapResult> _mapCache = new();
    private readonly Dictionary<Type, string> _qualifiedNameCache = new();
    private readonly DocumentationGenerator _docxgen;

    public TypeMapper(DocumentationGenerator docxgen)
    {
        _docxgen = docxgen;
    }

    public sealed record MapResult(string Name, LuaTypePrecedence Precedence);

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

        Type? declaringType = typeInfo.DeclaringType;
        Stack<Type> types = [];
        while (declaringType != null)
        {
            types.Push(declaringType);
            declaringType = declaringType.DeclaringType;
        }

        while (types.Count > 0)
        {
            declaringType = types.Pop();
            names.Add(declaringType.Name);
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
            List<LuaParameter> parameters = [];
            List<LuaReturnType> returnTypes = [];

            if (invokeMethod != null)
            {
                parameters = _docxgen.TypeGenerator.GenerateParameters(invokeMethod, considerOpPrec: true);
                returnTypes = _docxgen.TypeGenerator.GenerateReturnTypes(invokeMethod, LuaTypePrecedence.Atom);
            }

            var parameterList = LuaCallable.GenerateParameterList(parameters, forAnnotation: true);
            var returnList = returnTypes.Count > 0 ? $": {LuaCallable.GenerateReturnTypeList(returnTypes)}" : "";
            return new($"fun({parameterList}){returnList}", LuaTypePrecedence.Function);
        }

        if (Nullable.GetUnderlyingType(type) is Type underlyingType)
        {
            return new($"{MapToLuaType(underlyingType, LuaTypePrecedence.Union)}|nil", LuaTypePrecedence.Union);
        }

        if (LuaCompatibleTypeNames.TryGetValue(type, out string? compatibleTypeName))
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
