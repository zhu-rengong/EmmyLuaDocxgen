using System.Reflection;
using EmmyLuaDocxgen.Documentation;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class TypeContractBuilder(
    TypeRefResolver resolver,
    MemberCollector collector,
    XmlDocumentation documentation)
{
    public TypeModel Build(Type type)
    {
        string name = TypeIdentity.GetDocumentName(type);
        string namespaceName = TypeIdentity.GetNamespace(type);
        bool isDeprecated = RuntimeAttributes.HasAttribute(type, RuntimeAttributes.Obsolete);
        string? summary = documentation.GetTypeSummary(type);

        if (type.IsEnum)
        {
            return new TypeModel
            {
                Name = name,
                Namespace = namespaceName,
                Kind = TypeModelKind.Enum,
                EnumMembers = BuildEnumMembers(type),
                Documentation = summary,
                IsDeprecated = isDeprecated
            };
        }

        if (TypeRefResolver.IsDelegate(type))
        {
            return new TypeModel
            {
                Name = name,
                Namespace = namespaceName,
                Kind = TypeModelKind.DelegateAlias,
                GenericParameters = [.. type.GetGenericArguments().Select(argument => argument.Name)],
                AliasType = resolver.Resolve(type),
                Documentation = summary,
                IsDeprecated = isDeprecated
            };
        }

        return new TypeModel
        {
            Name = name,
            Namespace = namespaceName,
            Kind = TypeModelKind.Class,
            GenericParameters = type.IsGenericTypeDefinition
                ? [.. type.GetGenericArguments().Select(argument => argument.Name)]
                : [],
            BaseType = ResolveBaseType(type),
            Members = [.. collector.Collect(type).Select(member => WithDocumentation(type, member))],
            Documentation = summary,
            IsDeprecated = isDeprecated
        };
    }

    private LuaTypeRef? ResolveBaseType(Type type)
    {
        string selfName = TypeIdentity.GetDocumentName(type);

        if (type.IsInterface)
        {
            foreach (Type candidate in type.GetInterfaces())
            {
                LuaTypeRef resolved = resolver.Resolve(candidate);

                if (resolved is not (NamedTypeRef or GenericTypeRef))
                {
                    continue;
                }

                string candidateName = resolved switch
                {
                    NamedTypeRef named => named.Name,
                    GenericTypeRef generic => generic.Name,
                    _ => string.Empty
                };

                if (candidateName == selfName)
                {
                    continue;
                }

                return resolved;
            }

            return null;
        }

        Type? baseType = type.BaseType;

        if (baseType is null
            || baseType.FullName is "System.Object" or "System.ValueType" or "System.Enum"
            || baseType.FullName == type.FullName)
        {
            return null;
        }

        LuaTypeRef resolvedBase = resolver.Resolve(baseType);
        string baseName = resolvedBase switch
        {
            NamedTypeRef named => named.Name,
            GenericTypeRef generic => generic.Name,
            _ => string.Empty
        };

        return resolvedBase is (NamedTypeRef or GenericTypeRef) && baseName != selfName ? resolvedBase : null;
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

    private MemberModel WithDocumentation(Type type, MemberModel member)
    {
        MemberInfo? memberInfo = FindMember(type, member);

        if (memberInfo is null)
        {
            return member;
        }

        string? summary = documentation.GetMemberSummary(memberInfo);

        if (summary is null)
        {
            return member;
        }

        return member switch
        {
            FieldModel field => field with { Documentation = summary },
            MethodModel method => method with { Documentation = summary },
            EventModel eventModel => eventModel with { Documentation = summary },
            _ => member
        };
    }

    private static MemberInfo? FindMember(Type type, MemberModel member)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            | BindingFlags.Static | BindingFlags.DeclaredOnly;

        return member switch
        {
            FieldModel field => (MemberInfo?)type.GetProperty(field.Name, flags) ?? type.GetField(field.Name, flags),
            MethodModel { Name: "__new" } => type.GetConstructors(flags).FirstOrDefault(),
            MethodModel method => type.GetMethods(flags).FirstOrDefault(candidate =>
                candidate.Name == method.Name || candidate.Name.EndsWith("." + method.Name, StringComparison.Ordinal)),
            EventModel eventModel => type.GetEvent(eventModel.Name, flags),
            _ => null
        };
    }
}
