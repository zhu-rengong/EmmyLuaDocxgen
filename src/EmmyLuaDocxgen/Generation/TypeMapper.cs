using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Generation;

internal sealed class TypeMapper
{
    public const string UserdataTypeName = "userdata";

    private const string VoidTypeName = "System.Void";
    private const string NilTypeName = "nil";

    private static readonly FrozenDictionary<string, string> LuaCompatibleTypeNames =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["System.Object"] = UserdataTypeName,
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

    private readonly Dictionary<Type, LuaTypeExpr?> _mapCache = new();

    public LuaTypeExpr? MapType(Type type)
    {
        if (!_mapCache.TryGetValue(type, out LuaTypeExpr? result))
        {
            result = MapTypeInternal(type);
            _mapCache[type] = result;
        }

        return result;
    }

    public LuaTypeExpr MapRequired(Type type) =>
        MapType(type) ?? throw new InvalidOperationException($"Type '{type}' cannot be mapped to a Lua type.");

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

    private LuaTypeExpr? MapTypeInternal(Type type)
    {
        if (type.FullName == VoidTypeName)
        {
            return null;
        }

        if (type.IsGenericMethodParameter)
        {
            return new LuaNameType(type.Name);
        }

        if (type.IsEnum)
        {
            return new LuaNameType(GetQualifiedTypeName(type));
        }

        if (type.IsArray)
        {
            return new LuaArrayType(MapRequired(type.GetElementType()!));
        }

        if (type.IsByRef)
        {
            return MapType(type.GetElementType()!);
        }

        if (TypeHelper.IsDelegateType(type))
        {
            var invokeMethod = type.GetMethod("Invoke");

            if (invokeMethod is null)
            {
                return new LuaFunctionType([], []);
            }

            return new LuaFunctionType(
                SignatureBuilder.GenerateParameters(invokeMethod, this),
                SignatureBuilder.GenerateReturnTypes(invokeMethod, this));
        }

        if (TypeHelper.IsNullable(type, out Type? underlyingType))
        {
            return new LuaUnionType([MapRequired(underlyingType), new LuaNameType(NilTypeName)]);
        }

        if (TryGetCompatibleTypeName(type, out string? compatibleTypeName))
        {
            return new LuaNameType(compatibleTypeName);
        }

        string qualifiedName = GetQualifiedTypeName(type);

        return qualifiedName == UserdataTypeName ? MapComposite(type) : new LuaNameType(qualifiedName);
    }

    private LuaTypeExpr MapComposite(Type type)
    {
        List<LuaTypeExpr> parts = [new LuaNameType(UserdataTypeName)];
        HashSet<string> visitedIndexers = [];

        foreach (var inheritedType in TypeHelper.GetInheritanceHierarchy(type))
        {
            foreach (var property in inheritedType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters() is not { Length: 1 } indexParameters)
                {
                    continue;
                }

                LuaTypeExpr keyType = MapRequired(indexParameters[0].ParameterType);

                if (visitedIndexers.Add(LuaTypePrinter.Print(keyType, LuaTypePrecedence.Union)))
                {
                    parts.Add(new LuaTableType(keyType, MapRequired(property.PropertyType)));
                }
            }
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerable<>), out var enumerableImplementation))
        {
            parts.Add(CreateSequenceFunction(enumerableImplementation));
        }

        if (type.ImplementsGenericInterface(typeof(IEnumerator<>), out var enumeratorImplementation))
        {
            parts.Add(CreateSequenceFunction(enumeratorImplementation));
        }

        return parts.Count == 1 ? parts[0] : new LuaUnionType(parts);
    }

    private LuaFunctionType CreateSequenceFunction(Type genericInterfaceImplementation) =>
        new([], [new LuaReturnType(MapRequired(genericInterfaceImplementation.GetGenericArguments()[0]))]);
}
