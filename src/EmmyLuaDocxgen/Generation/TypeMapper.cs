using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using EmmyLuaDocxgen.Lua;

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

    private readonly ExternalTypeRegistry _externalTypes;
    private readonly GenericNameAllocator _genericNameAllocator;
    private readonly Dictionary<Type, LuaTypeExpr?> _mapCache = [];
    private readonly object _gate = new();

    public TypeMapper()
        : this(new ExternalTypeRegistry([]))
    {
    }

    public TypeMapper(ExternalTypeRegistry externalTypes)
        : this(externalTypes, new GenericNameAllocator())
    {
    }

    internal TypeMapper(ExternalTypeRegistry externalTypes, GenericNameAllocator genericNameAllocator)
    {
        _externalTypes = externalTypes;
        _genericNameAllocator = genericNameAllocator;
    }

    public LuaTypeExpr? MapType(Type type)
    {
        lock (_gate)
        {
            if (!_mapCache.TryGetValue(type, out LuaTypeExpr? result))
            {
                result = MapTypeInternal(type);
                _mapCache[type] = result;
            }

            return result;
        }
    }

    public LuaTypeExpr MapRequired(Type type) =>
        MapType(type) ?? throw new InvalidOperationException($"Type '{type}' cannot be mapped to a Lua type.");

    public string GetQualifiedTypeName(Type type) => TypeHelper.GetQualifiedTypeName(type);

    public IReadOnlyList<string> GetGenericParameterNames(Type type) =>
        _genericNameAllocator.GetTypeParameterNames(type);

    public IReadOnlyList<string> GetMethodGenericParameterNames(MethodInfo method) =>
        _genericNameAllocator.GetMethodParameterNames(method);

    public string GetGenericParameterName(Type parameter) => _genericNameAllocator.GetParameterName(parameter);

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

        if (type.IsGenericMethodParameter || type.IsGenericTypeParameter)
        {
            return new LuaNameType(GetGenericParameterName(type));
        }

        if (type.IsPointer || type.IsFunctionPointer)
        {
            return new LuaNameType(UserdataTypeName);
        }

        if (type.IsEnum)
        {
            string enumName = GetQualifiedTypeName(type);
            _externalTypes.Register(enumName, []);

            return new LuaNameType(enumName);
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

        if (type.IsGenericType)
        {
            if (string.IsNullOrEmpty(qualifiedName))
            {
                return new LuaNameType(UserdataTypeName);
            }

            Type definition = type.GetGenericTypeDefinition();
            _externalTypes.Register(qualifiedName, _genericNameAllocator.GetTypeParameterNames(definition));

            return new LuaGenericType(
                qualifiedName,
                type.GetGenericArguments().Select(MapRequired).ToList());
        }

        if (string.IsNullOrEmpty(qualifiedName))
        {
            return new LuaNameType(UserdataTypeName);
        }

        _externalTypes.Register(qualifiedName, []);

        return new LuaNameType(qualifiedName);
    }
}
