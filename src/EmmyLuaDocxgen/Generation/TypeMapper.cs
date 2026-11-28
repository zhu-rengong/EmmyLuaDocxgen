using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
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

    public const string Object = "System.Object";

    private const string VoidTypeName = "System.Void";

    private static readonly FrozenDictionary<string, string> LuaCompatibleTypeNames =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["System.Object"] = "userdata",
            ["System.Boolean"] = "boolean",
            ["System.SByte"] = "integer",
            ["System.Int16"] = "integer",
            ["System.Int32"] = "integer",
            ["System.Int64"] = "integer",
            ["System.Byte"] = "integer",
            ["System.UInt16"] = "integer",
            ["System.UInt32"] = "integer",
            ["System.UInt64"] = "integer",
            ["System.Single"] = "number",
            ["System.Double"] = "number",
            ["System.Decimal"] = "number",
            ["System.Char"] = "string",
            ["System.String"] = "string",
            ["System.Text.StringBuilder"] = "string",
            ["System.IntPtr"] = "integer",
            ["System.UIntPtr"] = "integer"
        }.ToFrozenDictionary(StringComparer.Ordinal);

    private readonly Dictionary<Type, MapResult> _mapCache = new();

    public sealed record MapResult(string Name, LuaTypePrecedence Precedence);

    public string MapToLuaType(Type type, LuaTypePrecedence minimumPrecedence = LuaTypePrecedence.Function)
    {
        MapResult result = Map(type);

        return result.Precedence < minimumPrecedence ? $"({result.Name})" : result.Name;
    }

    public string GetQualifiedTypeName(Type type) => TypeHelper.GetQualifiedTypeName(type);

    public bool TryGetCompatibleTypeName(Type type, [NotNullWhen(true)] out string? compatibleTypeName)
    {
        if (type.FullName is string fullName && LuaCompatibleTypeNames.TryGetValue(fullName, out var mappedName))
        {
            compatibleTypeName = mappedName;
            return true;
        }

        compatibleTypeName = null;
        return false;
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

    private MapResult MapTypeInternal(Type type)
    {
        if (type.FullName == VoidTypeName)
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
                parameters = SignatureBuilder.GenerateParameters(invokeMethod, this, considerOpPrec: true);
                returnTypes = SignatureBuilder.GenerateReturnTypes(invokeMethod, this, LuaTypePrecedence.Atom);
            }

            var parameterList = LuaCallable.GenerateParameterList(parameters, forAnnotation: true);
            var returnList = returnTypes.Count > 0 ? $": {LuaCallable.GenerateReturnTypeList(returnTypes)}" : "";
            return new($"fun({parameterList}){returnList}", LuaTypePrecedence.Function);
        }

        if (TypeHelper.IsNullable(type, out Type? underlyingType))
        {
            return new($"{MapToLuaType(underlyingType, LuaTypePrecedence.Union)}|nil", LuaTypePrecedence.Union);
        }

        if (TryGetCompatibleTypeName(type, out string? compatibleTypeName))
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
