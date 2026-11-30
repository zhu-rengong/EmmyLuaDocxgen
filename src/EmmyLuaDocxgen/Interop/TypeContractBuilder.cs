using System.Reflection;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class TypeContractBuilder(TypeRefResolver resolver, MemberCollector collector)
{
    private const string VoidTypeName = "System.Void";
    private const string DelegateTypeName = "System.Delegate";
    private const string NullableTypeName = "System.Nullable`1";

    private static readonly Dictionary<string, string> PrimitiveBaseNames = new(StringComparer.Ordinal)
    {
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
        ["System.String"] = "string"
    };

    public TypeModel Build(Type type)
    {
        string name = TypeIdentity.GetDocumentName(type);
        string namespaceName = TypeIdentity.GetNamespace(type);
        bool isDeprecated = RuntimeAttributes.HasAttribute(type, RuntimeAttributes.Obsolete);

        if (type.IsEnum)
        {
            return new TypeModel
            {
                Name = name,
                Namespace = namespaceName,
                Kind = TypeModelKind.Enum,
                EnumMembers = BuildEnumMembers(type),
                IsDeprecated = isDeprecated
            };
        }

        if (IsDelegate(type))
        {
            return new TypeModel
            {
                Name = name,
                Namespace = namespaceName,
                Kind = TypeModelKind.DelegateAlias,
                GenericParameters = [.. type.GetGenericArguments()
                    .Select(argument => new GenericParameterModel(argument.Name, null))],
                AliasType = resolver.Resolve(type),
                IsDeprecated = isDeprecated
            };
        }

        return new TypeModel
        {
            Name = name,
            Namespace = namespaceName,
            Kind = TypeModelKind.Class,
            GenericParameters = type.IsGenericTypeDefinition
                ? [.. type.GetGenericArguments().Select(argument => new GenericParameterModel(argument.Name, null))]
                : [],
            BaseTypes = CollectBaseTypes(type),
            Members = collector.Collect(type),
            IsDeprecated = isDeprecated
        };
    }

    private List<LuaTypeRef> CollectBaseTypes(Type type)
    {
        List<LuaTypeRef> baseTypes = [];
        string typeName = TypeIdentity.GetDocumentName(type);
        Type? baseType = type.BaseType;

        if (baseType is not null && TypeIdentity.GetDocumentName(baseType) != typeName)
        {
            baseTypes.Add(resolver.Resolve(baseType));
        }

        if (type.FullName is string fullName && PrimitiveBaseNames.TryGetValue(fullName, out string? primitiveName))
        {
            baseTypes.Add(new NamedTypeRef(primitiveName));
        }

        foreach (Type interfaceType in type.GetInterfaces())
        {
            if (interfaceType.Assembly != type.Assembly
                || TypeIdentity.GetDocumentName(interfaceType) == typeName)
            {
                continue;
            }

            baseTypes.Add(resolver.Resolve(interfaceType));
        }

        return baseTypes;
    }

    private static IReadOnlyList<EnumMemberModel> BuildEnumMembers(Type type)
    {
        Type underlying = Enum.GetUnderlyingType(type);
        List<(string Name, ulong Sort, string Text)> members = [];

        foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            object? value = field.GetRawConstantValue();

            if (value is null)
            {
                continue;
            }

            members.Add((
                field.Name,
                ToUnsigned(value, underlying),
                Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)!));
        }

        members.Sort((left, right) => left.Sort.CompareTo(right.Sort));

        return [.. members.Select(member => new EnumMemberModel(member.Name, member.Text))];
    }

    private static ulong ToUnsigned(object value, Type underlying) => underlying.FullName switch
    {
        "System.SByte" => unchecked((ulong)Convert.ToSByte(value)),
        "System.Int16" => unchecked((ulong)Convert.ToInt16(value)),
        "System.Int32" => unchecked((ulong)Convert.ToInt32(value)),
        "System.Int64" => unchecked((ulong)Convert.ToInt64(value)),
        "System.Byte" => Convert.ToByte(value),
        "System.UInt16" => Convert.ToUInt16(value),
        "System.UInt32" => Convert.ToUInt32(value),
        "System.UInt64" => Convert.ToUInt64(value),
        _ => 0
    };

    private static bool IsDelegate(Type type) => TypeRefResolver.IsDelegate(type);
}
