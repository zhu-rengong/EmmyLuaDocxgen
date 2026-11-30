using System.Reflection;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class MemberCollector(
    TypeRefResolver resolver,
    RestrictionSet restrictions,
    bool includeNonPublic)
{
    public const string ConstructorName = "__new";

    private const BindingFlags MemberFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static
        | BindingFlags.DeclaredOnly;

    private const BindingFlags PublicInstanceConstructorFlags =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private const string NilTypeName = "nil";

    public IReadOnlyList<MemberModel> Collect(Type type)
    {
        List<MemberModel> members = [];

        AddFields(type, members);
        AddIndexers(type, members);
        AddOperators(type, members);
        AddMethods(type, members);
        AddGenericMethods(type, members);
        AddConstructors(type, members);

        return members;
    }

    private void AddFields(Type type, List<MemberModel> members)
    {
        HashSet<string> visited = new(StringComparer.Ordinal);

        foreach (PropertyInfo property in type.GetProperties(MemberFlags)
                     .Where(property => property.GetIndexParameters().Length == 0))
        {
            if (RuntimeAttributes.HasAttribute(property, RuntimeAttributes.CompilerGenerated)
                || restrictions.IsMemberRemoved(type, property.Name)
                || !visited.Add(property.Name))
            {
                continue;
            }

            MemberAccess access = MemberAccessMapper.FromProperty(property);

            if (!IsVisible(access))
            {
                continue;
            }

            members.Add(new FieldModel(
                GetComplexMemberName(property.Name),
                resolver.Resolve(property.PropertyType),
                access));
        }

        foreach (FieldInfo field in type.GetFields(MemberFlags).OrderBy(field => field.IsStatic))
        {
            if (RuntimeAttributes.HasAttribute(field, RuntimeAttributes.CompilerGenerated)
                || restrictions.IsMemberRemoved(type, field.Name)
                || !visited.Add(field.Name))
            {
                continue;
            }

            MemberAccess access = MemberAccessMapper.FromField(field);

            if (!IsVisible(access))
            {
                continue;
            }

            members.Add(new FieldModel(
                GetComplexMemberName(field.Name),
                resolver.Resolve(field.FieldType),
                access));
        }
    }

    private void AddIndexers(Type type, List<MemberModel> members)
    {
        HashSet<string> visited = new(StringComparer.Ordinal);

        foreach (PropertyInfo property in type.GetProperties(MemberFlags))
        {
            ParameterInfo[] indexParameters = property.GetIndexParameters();

            if (indexParameters.Length != 1
                || RuntimeAttributes.HasAttribute(property, RuntimeAttributes.CompilerGenerated))
            {
                continue;
            }

            LuaTypeRef keyType = resolver.Resolve(indexParameters[0].ParameterType);

            if (!visited.Add(Describe(keyType)))
            {
                continue;
            }

            members.Add(new IndexerModel(keyType, resolver.Resolve(property.PropertyType)));
        }
    }

    private void AddOperators(Type type, List<MemberModel> members)
    {
        foreach (MethodInfo method in type.GetMethods(MemberFlags))
        {
            if (!method.IsSpecialName
                || method.IsGenericMethod
                || RuntimeAttributes.HasAttribute(method, RuntimeAttributes.CompilerGenerated))
            {
                continue;
            }

            Type[] parameterTypes = [.. method.GetParameters().Select(parameter => parameter.ParameterType)];

            if (parameterTypes.Length < 1 || !IsDeclaringType(parameterTypes[0], type))
            {
                continue;
            }

            (string Name, bool Binary)? mapping = method.Name switch
            {
                "op_Addition" => ("add", true),
                "op_Subtraction" => ("sub", true),
                "op_Multiply" => ("mul", true),
                "op_Division" => ("div", true),
                "op_UnaryNegation" => ("unm", false),
                _ => null
            };

            if (mapping is not { } luaOperator)
            {
                continue;
            }

            LuaTypeRef? inputType = luaOperator.Binary && parameterTypes.Length > 1
                ? resolver.Resolve(parameterTypes[1])
                : null;

            members.Add(new OperatorModel(luaOperator.Name, inputType, resolver.Resolve(method.ReturnType)));
        }
    }

    private void AddMethods(Type type, List<MemberModel> members)
    {
        foreach (var group in type.GetMethods(MemberFlags)
                     .Where(method => !method.IsSpecialName
                         && !method.IsGenericMethod
                         && !RuntimeAttributes.HasAttribute(method, RuntimeAttributes.CompilerGenerated)
                         && !restrictions.IsMemberRemoved(type, method.Name))
                     .GroupBy(
                         method => (
                             Name: GetSimpleMemberName(method.Name),
                             Access: MemberAccessMapper.FromMethod(method),
                             IsAsync: TypeRefResolver.IsAsyncMethod(method))))
        {
            List<MethodInfo> overloads = [.. group.OrderBy(method => method.GetParameters().Length)];
            MethodInfo primary = overloads[0];

            if (!IsVisible(group.Key.Access))
            {
                continue;
            }

            IReadOnlyList<GenericParameterModel> genericParameters =
                primary.IsStatic || type.IsGenericType ? GetClassGenericParameters(type) : [];
            int leadingGenericCount = primary.IsStatic ? genericParameters.Count : 0;
            List<FunctionTypeRef> overloadTypes = [];

            foreach (MethodInfo overload in overloads.Skip(1))
            {
                overloadTypes.Add(new FunctionTypeRef(
                    BuildParameters(overload, overload.IsStatic ? genericParameters.Count : 0),
                    [.. BuildReturns(overload).Select(returnModel => returnModel.Type)]));
            }

            members.Add(new MethodModel(
                group.Key.Name,
                primary.IsStatic,
                group.Key.Access,
                genericParameters,
                BuildParameters(primary, leadingGenericCount),
                BuildReturns(primary),
                overloadTypes,
                RuntimeAttributes.HasAttribute(primary, RuntimeAttributes.Obsolete),
                group.Key.IsAsync,
                !TypeRefResolver.IsVoid((primary as MethodInfo)?.ReturnType ?? typeof(void))));
        }
    }

    private void AddGenericMethods(Type type, List<MemberModel> members)
    {
        foreach (MethodInfo method in type.GetMethods(MemberFlags)
                     .Where(method => !method.IsSpecialName
                         && method.IsGenericMethod
                         && !RuntimeAttributes.HasAttribute(method, RuntimeAttributes.CompilerGenerated)
                         && !restrictions.IsMemberRemoved(type, method.Name)))
        {
            MemberAccess access = MemberAccessMapper.FromMethod(method);

            if (!IsVisible(access))
            {
                continue;
            }

            List<GenericParameterModel> methodGenericParameters = [.. method.GetGenericArguments()
                .Select(argument => new GenericParameterModel(
                    GetGenericParameterName(argument),
                    GetGenericConstraint(argument)))];

            List<GenericParameterModel> genericParameters = method.IsStatic || type.IsGenericType
                ? [.. GetClassGenericParameters(type), .. methodGenericParameters]
                : methodGenericParameters;
            int leadingGenericCount = method.IsStatic
                ? genericParameters.Count
                : methodGenericParameters.Count;

            members.Add(new MethodModel(
                GetSimpleMemberName(method.Name),
                method.IsStatic,
                access,
                genericParameters,
                BuildParameters(method, leadingGenericCount),
                BuildReturns(method),
                [],
                RuntimeAttributes.HasAttribute(method, RuntimeAttributes.Obsolete),
                TypeRefResolver.IsAsyncMethod(method),
                !TypeRefResolver.IsVoid(method.ReturnType)));
        }
    }

    private void AddConstructors(Type type, List<MemberModel> members)
    {
        List<ConstructorInfo> constructors = [.. type.GetConstructors(PublicInstanceConstructorFlags)
            .OrderBy(constructor => constructor.GetParameters().Length)];

        if (constructors.Count == 0)
        {
            return;
        }

        IReadOnlyList<GenericParameterModel> classGenericParameters = GetClassGenericParameters(type);
        LuaTypeRef returnType = CreateTypeReference(type, classGenericParameters);
        int leadingGenericCount = classGenericParameters.Count;
        ConstructorInfo primary = constructors[0];
        List<FunctionTypeRef> overloadTypes = [];

        foreach (ConstructorInfo overload in constructors.Skip(1))
        {
            overloadTypes.Add(new FunctionTypeRef(
                BuildParameters(overload, leadingGenericCount),
                [returnType]));
        }

        members.Add(new MethodModel(
            ConstructorName,
            true,
            MemberAccessMapper.FromMethod(primary),
            classGenericParameters,
            BuildParameters(primary, leadingGenericCount),
            [new ReturnModel(null, returnType)],
            overloadTypes,
            RuntimeAttributes.HasAttribute(primary, RuntimeAttributes.Obsolete),
            false,
            false));
    }

    private List<ParameterModel> BuildParameters(MethodBase method, int leadingGenericCount)
    {
        List<ParameterModel> parameters = [];
        HashSet<string> used = new(StringComparer.Ordinal);

        for (int index = 0; index < leadingGenericCount; index++)
        {
            used.Add($"generic{index}");
            parameters.Add(new ParameterModel($"generic{index}", LuaTypeRef.Userdata, false, false));
        }

        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (parameter.IsOut)
            {
                continue;
            }

            bool isVariadic = RuntimeAttributes.HasAttribute(parameter, RuntimeAttributes.ParamArray);
            LuaTypeRef parameterType = resolver.Resolve(
                isVariadic ? parameter.ParameterType.GetElementType()! : parameter.ParameterType);

            parameters.Add(new ParameterModel(
                AllocateName(LuaKeywords.EscapeIfKeyword(parameter.Name ?? "arg"), used),
                parameterType,
                parameter.IsOptional && !isVariadic,
                isVariadic));
        }

        return parameters;
    }

    private List<ReturnModel> BuildReturns(MethodBase method)
    {
        List<ReturnModel> returns = [];
        Type returnType = method is MethodInfo methodInfo ? methodInfo.ReturnType : typeof(void);
        ParameterInfo[] byRefParameters = [.. method.GetParameters()
            .Where(parameter => parameter.ParameterType.IsByRef)];

        if (TypeRefResolver.IsVoid(returnType))
        {
            if (byRefParameters.Length > 0)
            {
                returns.Add(new ReturnModel(null, new NamedTypeRef(NilTypeName)));
            }
        }
        else
        {
            returns.Add(new ReturnModel(null, resolver.Resolve(returnType)));
        }

        foreach (ParameterInfo parameter in byRefParameters)
        {
            returns.Add(new ReturnModel(
                parameter.Name,
                resolver.Resolve(parameter.ParameterType.GetElementType()!)));
        }

        return returns;
    }

    private IReadOnlyList<GenericParameterModel> GetClassGenericParameters(Type type) =>
        type.IsGenericType
            ? [.. type.GetGenericArguments().Select(argument => new GenericParameterModel(
                GetGenericParameterName(argument),
                GetGenericConstraint(argument)))]
            : [];

    private static LuaTypeRef CreateTypeReference(Type type, IReadOnlyList<GenericParameterModel> genericParameters)
    {
        string name = TypeIdentity.GetDocumentName(type);

        return genericParameters.Count == 0
            ? new NamedTypeRef(name)
            : new GenericTypeRef(name, [.. genericParameters.Select(parameter => (LuaTypeRef)new NamedTypeRef(parameter.Name))]);
    }

    private LuaTypeRef? GetGenericConstraint(Type genericArgument)
    {
        Type? baseConstraint = null;
        Type? interfaceConstraint = null;
        Type? parameterConstraint = null;

        foreach (Type constraint in genericArgument.GetGenericParameterConstraints())
        {
            if (constraint.IsGenericParameter)
            {
                parameterConstraint ??= constraint;
            }
            else if (constraint.IsInterface)
            {
                interfaceConstraint ??= constraint;
            }
            else
            {
                baseConstraint ??= constraint;
            }
        }

        Type? selected = baseConstraint ?? interfaceConstraint ?? parameterConstraint;

        if (selected is not null)
        {
            return selected.ContainsGenericParameters ? null : resolver.Resolve(selected);
        }

        if (genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
        {
            return LuaTypeRef.Userdata;
        }

        if (genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
        {
            return new NamedTypeRef("System.ValueType");
        }

        return null;
    }

    private static string GetGenericParameterName(Type parameter)
    {
        string name = string.IsNullOrWhiteSpace(parameter.Name) ? "T" : parameter.Name;

        return LuaKeywords.IsStatementKeyword(name) || LuaKeywords.IsReservedTypeName(name)
            ? $"__{name}__"
            : name;
    }

    private bool IsVisible(MemberAccess access) => access == MemberAccess.Public || includeNonPublic;

    private static bool IsDeclaringType(Type parameterType, Type type)
    {
        if (parameterType.IsGenericType && type.IsGenericTypeDefinition)
        {
            return parameterType.GetGenericTypeDefinition() == type;
        }

        return parameterType == type;
    }

    private static string GetSimpleMemberName(string name)
    {
        int lastDot = name.LastIndexOf('.');

        return lastDot > 0 ? name[(lastDot + 1)..] : name;
    }

    private static string GetComplexMemberName(string name) =>
        name.Contains('<', StringComparison.Ordinal)
        || name.Contains('.', StringComparison.Ordinal)
        || name.Contains('>', StringComparison.Ordinal)
            ? $"[\"{name}\"]"
            : name;

    private static string AllocateName(string name, HashSet<string> used)
    {
        string candidate = name;
        int suffix = 2;

        while (!used.Add(candidate))
        {
            candidate = $"{name}{suffix++}";
        }

        return candidate;
    }

    private static string Describe(LuaTypeRef type) => type switch
    {
        NamedTypeRef named => named.Name,
        ArrayTypeRef array => $"{Describe(array.Element)}[]",
        UnionTypeRef union => string.Join(" | ", union.Members.Select(Describe)),
        GenericTypeRef generic => $"{generic.Name}<{string.Join(", ", generic.Arguments.Select(Describe))}>",
        FunctionTypeRef => "fun",
        _ => LuaTypeRef.Any.Name
    };
}
