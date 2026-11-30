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

    private const BindingFlags ConstructorFlags =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private const int MaxEventDelegateParameters = 16;

    private static readonly Dictionary<string, string> DispatchedOperators = new(StringComparer.Ordinal)
    {
        ["op_Addition"] = "add",
        ["op_Subtraction"] = "sub",
        ["op_Multiply"] = "mul",
        ["op_Division"] = "div",
        ["op_Modulus"] = "mod",
        ["op_UnaryNegation"] = "unm"
    };

    public IReadOnlyList<MemberModel> Collect(Type type)
    {
        HashSet<string> hidden = new(RuntimeAttributes.GetHiddenMemberNames(type), StringComparer.Ordinal);
        List<MemberModel> members = [];
        HashSet<string> claimed = new(StringComparer.Ordinal);

        List<MethodInfo> methods = [];
        List<MethodInfo> genericMethods = [];
        List<PropertyInfo> properties = [];
        List<FieldInfo> fields = [];
        List<EventInfo> events = [];

        foreach (MethodInfo method in type.GetMethods(MemberFlags))
        {
            if (method.IsSpecialName
                || hidden.Contains(method.Name)
                || restrictions.IsMemberRemoved(type, method.Name)
                || RuntimeAttributes.HasAttribute(method, RuntimeAttributes.CompilerGenerated))
            {
                continue;
            }

            if (method.IsGenericMethodDefinition)
            {
                genericMethods.Add(method);
            }
            else
            {
                methods.Add(method);
            }
        }

        foreach (PropertyInfo property in type.GetProperties(MemberFlags))
        {
            if (property.IsSpecialName
                || property.GetIndexParameters().Length > 0
                || hidden.Contains(property.Name)
                || restrictions.IsMemberRemoved(type, property.Name)
                || RuntimeAttributes.HasAttribute(property, RuntimeAttributes.CompilerGenerated))
            {
                continue;
            }

            properties.Add(property);
        }

        foreach (FieldInfo field in type.GetFields(MemberFlags))
        {
            if (field.IsSpecialName
                || hidden.Contains(field.Name)
                || restrictions.IsMemberRemoved(type, field.Name)
                || RuntimeAttributes.HasAttribute(field, RuntimeAttributes.CompilerGenerated))
            {
                continue;
            }

            fields.Add(field);
        }

        foreach (EventInfo eventInfo in type.GetEvents(MemberFlags))
        {
            if (eventInfo.IsSpecialName
                || hidden.Contains(eventInfo.Name)
                || restrictions.IsMemberRemoved(type, eventInfo.Name))
            {
                continue;
            }

            events.Add(eventInfo);
        }

        AddMethods(methods, type, claimed, members);
        AddMethods(genericMethods, type, claimed, members);
        AddProperties(properties, type, claimed, members);
        AddFields(fields, type, claimed, members);
        AddEvents(events, type, claimed, members);
        AddIndexers(type, members);
        AddOperators(type, members);
        AddConstructors(type, claimed, members);

        return members;
    }

    private void AddMethods(
        List<MethodInfo> methods,
        Type type,
        HashSet<string> claimed,
        List<MemberModel> members)
    {
        foreach (var group in methods
                     .GroupBy(GetMemberName, StringComparer.Ordinal)
                     .OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            List<MethodInfo> exposed = [.. group
                .Where(method => IsExposed(method, type) && IsMethodCompatible(method))
                .OrderBy(method => method.GetParameters().Length)
                .ThenBy(method => method.MetadataToken)];

            if (exposed.Count == 0 || !claimed.Add(group.Key))
            {
                continue;
            }

            MethodInfo primary = exposed[0];
            List<string> genericParameters = primary.IsGenericMethodDefinition
                ? [.. primary.GetGenericArguments().Select(argument => argument.Name)]
                : [];
            List<FunctionTypeRef> overloads = [];

            foreach (MethodInfo overload in exposed.Skip(1))
            {
                overloads.Add(new FunctionTypeRef(
                    BuildParameters(overload),
                    [.. BuildReturns(overload).Select(returnModel => returnModel.Type)]));
            }

            members.Add(new MethodModel(
                group.Key,
                primary.IsStatic,
                MemberAccessMapper.FromMethod(primary),
                genericParameters,
                BuildParameters(primary),
                BuildReturns(primary),
                overloads,
                RuntimeAttributes.HasAttribute(primary, RuntimeAttributes.Obsolete),
                TypeRefResolver.IsAsyncReturn(primary.ReturnType),
                null,
                GetUnavailableReason(primary)));
        }
    }

    private void AddProperties(
        List<PropertyInfo> properties,
        Type type,
        HashSet<string> claimed,
        List<MemberModel> members)
    {
        foreach (PropertyInfo property in properties.OrderBy(property => property.Name, StringComparer.Ordinal))
        {
            if (!claimed.Add(property.Name))
            {
                continue;
            }

            MemberAccess access = MemberAccessMapper.FromProperty(property);

            if (!IsVisible(access, property) || property.PropertyType.IsByRefLike)
            {
                continue;
            }

            members.Add(new FieldModel(
                property.Name,
                resolver.Resolve(property.PropertyType),
                access,
                null));
        }
    }

    private void AddFields(
        List<FieldInfo> fields,
        Type type,
        HashSet<string> claimed,
        List<MemberModel> members)
    {
        foreach (FieldInfo field in fields
                     .OrderBy(field => field.IsStatic)
                     .ThenBy(field => field.Name, StringComparer.Ordinal))
        {
            if (!claimed.Add(field.Name))
            {
                continue;
            }

            MemberAccess access = MemberAccessMapper.FromField(field);

            if (!IsVisible(access, field))
            {
                continue;
            }

            members.Add(new FieldModel(
                field.Name,
                resolver.Resolve(field.FieldType),
                access,
                null));
        }
    }

    private void AddEvents(
        List<EventInfo> events,
        Type type,
        HashSet<string> claimed,
        List<MemberModel> members)
    {
        foreach (EventInfo eventInfo in events.OrderBy(eventInfo => eventInfo.Name, StringComparer.Ordinal))
        {
            if (!claimed.Add(eventInfo.Name)
                || !IsEventCompatible(eventInfo)
                || !IsVisible(MemberAccessMapper.FromEvent(eventInfo), eventInfo))
            {
                continue;
            }

            members.Add(new EventModel(
                eventInfo.Name,
                MemberAccessMapper.FromEvent(eventInfo),
                resolver.Resolve(eventInfo.EventHandlerType!),
                null));
        }
    }

    private void AddIndexers(Type type, List<MemberModel> members)
    {
        HashSet<string> seen = new(StringComparer.Ordinal);

        foreach (PropertyInfo property in type.GetProperties(MemberFlags)
                     .OrderBy(property => property.GetIndexParameters().Length)
                     .ThenBy(property => MemberAccessMapper.FromProperty(property))
                     .ThenBy(property => property.Name, StringComparer.Ordinal))
        {
            ParameterInfo[] indexParameters = property.GetIndexParameters();

            if (indexParameters.Length != 1)
            {
                continue;
            }

            Type keyType = indexParameters[0].ParameterType;

            if (keyType.FullName == "System.String"
                || keyType.IsByRef
                || !seen.Add(TypeIdentity.GetDocumentName(keyType))
                || !IsVisible(MemberAccessMapper.FromProperty(property), property))
            {
                continue;
            }

            members.Add(new IndexerModel(
                resolver.Resolve(keyType),
                resolver.Resolve(property.PropertyType)));
        }
    }

    private void AddOperators(Type type, List<MemberModel> members)
    {
        HashSet<string> emitted = new(StringComparer.Ordinal);

        foreach (MethodInfo method in type.GetMethods(MemberFlags))
        {
            if (!DispatchedOperators.TryGetValue(method.Name, out string? operatorName))
            {
                continue;
            }

            ParameterInfo[] parameters = method.GetParameters();

            if (parameters.Length == 0 || !IsVisible(MemberAccessMapper.FromMethod(method), method))
            {
                continue;
            }

            LuaTypeRef? inputType = parameters.Length > 1 ? resolver.Resolve(parameters[1].ParameterType) : null;
            string key = $"{operatorName}|{(inputType is null ? string.Empty : Describe(inputType))}";

            if (!emitted.Add(key))
            {
                continue;
            }

            members.Add(new OperatorModel(operatorName, inputType, resolver.Resolve(method.ReturnType)));
        }

        if (HasLengthProperty(type) && emitted.Add("len|"))
        {
            members.Add(new OperatorModel("len", null, LuaTypeRef.Integer));
        }
    }

    private void AddConstructors(Type type, HashSet<string> claimed, List<MemberModel> members)
    {
        if (type.IsAbstract && !type.IsValueType)
        {
            return;
        }

        List<ConstructorInfo> constructors = [];

        foreach (ConstructorInfo constructor in type.GetConstructors(ConstructorFlags))
        {
            if (constructor.IsStatic || !IsVisible(MemberAccessMapper.FromMethod(constructor), constructor))
            {
                continue;
            }

            constructors.Add(constructor);
        }

        if (constructors.Count == 0 && !type.IsValueType)
        {
            return;
        }

        claimed.Add(ConstructorName);

        List<string> genericParameters = type.IsGenericTypeDefinition
            ? [.. type.GetGenericArguments().Select(argument => argument.Name)]
            : [];

        if (constructors.Count == 0)
        {
            members.Add(new MethodModel(
                ConstructorName,
                true,
                MemberAccess.Public,
                genericParameters,
                [],
                [new ReturnModel(null, resolver.Resolve(type))],
                [],
                false,
                false,
                null,
                null));

            return;
        }

        constructors.Sort((left, right) =>
            left.GetParameters().Length.CompareTo(right.GetParameters().Length));

        List<FunctionTypeRef> overloads = [];

        for (int index = 1; index < constructors.Count; index++)
        {
            overloads.Add(new FunctionTypeRef(
                BuildParameters(constructors[index]),
                [resolver.Resolve(type)]));
        }

        members.Add(new MethodModel(
            ConstructorName,
            true,
            MemberAccessMapper.FromMethod(constructors[0]),
            genericParameters,
            BuildParameters(constructors[0]),
            [new ReturnModel(null, resolver.Resolve(type))],
            overloads,
            RuntimeAttributes.HasAttribute(constructors[0], RuntimeAttributes.Obsolete),
            false,
            null,
            null));
    }

    private List<ParameterModel> BuildParameters(MethodBase method)
    {
        List<ParameterModel> parameters = [];
        HashSet<string> taken = new(
            method.GetParameters().Select(parameter => parameter.Name ?? string.Empty),
            StringComparer.Ordinal);

        if (method.IsGenericMethodDefinition)
        {
            int index = 0;

            foreach (Type genericArgument in method.GetGenericArguments())
            {
                string name = $"generic{index}";
                int suffix = 2;

                while (!taken.Add(name))
                {
                    name = $"generic{index}_{suffix++}";
                }

                parameters.Add(new ParameterModel(name, LuaTypeRef.Userdata, false, false));
                index++;
            }
        }

        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (parameter.IsOut || TypeRefResolver.IsInjectedParameter(parameter.ParameterType))
            {
                continue;
            }

            Type parameterType = parameter.ParameterType.IsByRef
                ? parameter.ParameterType.GetElementType()!
                : parameter.ParameterType;

            if (parameterType.IsPointer
                || parameterType.IsFunctionPointer
                || parameterType.IsByRefLike)
            {
                continue;
            }

            if (RuntimeAttributes.HasAttribute(parameter, RuntimeAttributes.ParamArray))
            {
                parameters.Add(new ParameterModel(
                    ParameterModel.VariadicName,
                    resolver.Resolve(parameterType.GetElementType() ?? parameterType),
                    false,
                    true));

                continue;
            }

            parameters.Add(new ParameterModel(
                parameter.Name ?? $"arg{parameters.Count}",
                resolver.Resolve(parameterType),
                RuntimeAttributes.HasDefaultValue(parameter),
                false));
        }

        return parameters;
    }

    private List<ReturnModel> BuildReturns(MethodBase method)
    {
        List<ReturnModel> returns = [];
        Type returnType = method is MethodInfo methodInfo ? methodInfo.ReturnType : typeof(void);

        if (TypeRefResolver.IsVoid(returnType))
        {
            if (method.GetParameters().Any(parameter => parameter.ParameterType.IsByRef))
            {
                returns.Add(new ReturnModel(null, LuaTypeRef.Nil));
            }
        }
        else if (!returnType.IsByRefLike)
        {
            returns.Add(new ReturnModel(null, resolver.Resolve(returnType)));
        }

        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (!parameter.ParameterType.IsByRef)
            {
                continue;
            }

            returns.Add(new ReturnModel(
                parameter.Name,
                resolver.Resolve(parameter.ParameterType.GetElementType()!)));
        }

        return returns;
    }

    private static string? GetUnavailableReason(MethodInfo method)
    {
        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (parameter.ParameterType.IsByRefLike)
            {
                return $"parameter '{parameter.Name}' is a ref struct and cannot be passed from Lua";
            }
        }

        if (method.ReturnType.IsByRefLike)
        {
            return $"return type '{method.ReturnType.Name}' is a ref struct and cannot be returned to Lua";
        }

        if (TypeRefResolver.GetDefinitionFullName(method.ReturnType) is TypeRefResolver.ValueTaskTypeName
            && !TypeRefResolver.IsAssignableTo(method.ReturnType, TypeRefResolver.TaskTypeName))
        {
            return "ValueTask is not registered in LuaCs and cannot be converted";
        }

        return null;
    }

    private bool IsVisible(MemberAccess access, MemberInfo member)
    {
        bool? declared = RuntimeAttributes.GetMoonSharpVisibility(member);

        return declared ?? (access == MemberAccess.Public || includeNonPublic);
    }

    private bool IsExposed(MethodBase method, Type type) =>
        IsVisible(MemberAccessMapper.FromMethod(method), method);

    private static bool IsMethodCompatible(MethodBase method)
    {
        if (method.ContainsGenericParameters && !method.IsGenericMethodDefinition)
        {
            return false;
        }

        ParameterInfo[] parameters = method.GetParameters();

        if (parameters.Any(parameter => parameter.ParameterType.IsPointer))
        {
            return false;
        }

        if (method is MethodInfo methodInfo && methodInfo.ReturnType.IsPointer)
        {
            return false;
        }

        return true;
    }

    private static bool IsEventCompatible(EventInfo eventInfo)
    {
        if (eventInfo.DeclaringType?.IsValueType == true
            || eventInfo.GetAddMethod(true) is null
            || eventInfo.GetRemoveMethod(true) is null
            || eventInfo.EventHandlerType is null)
        {
            return false;
        }

        MethodInfo? invoke = eventInfo.EventHandlerType.GetMethod("Invoke");

        if (invoke is null || !TypeRefResolver.IsVoid(invoke.ReturnType))
        {
            return false;
        }

        ParameterInfo[] parameters = invoke.GetParameters();

        if (parameters.Length > MaxEventDelegateParameters)
        {
            return false;
        }

        return parameters.All(parameter =>
            !parameter.ParameterType.IsValueType && !parameter.ParameterType.IsByRef);
    }

    private static bool HasLengthProperty(Type type)
    {
        foreach (string name in new[] { "Length", "Count" })
        {
            PropertyInfo? property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);

            if (property is not null
                && property.GetGetMethod() is not null
                && property.PropertyType.FullName == "System.Int32")
            {
                return true;
            }
        }

        return false;
    }

    private static string GetMemberName(MethodInfo method)
    {
        if (method.Name is "op_Explicit" or "op_Implicit")
        {
            return ConvertToName(method.ReturnType);
        }

        int lastDot = method.Name.LastIndexOf('.');

        return lastDot > 0 ? method.Name[(lastDot + 1)..] : method.Name;
    }

    private static string ConvertToName(Type type)
    {
        string name = type.Name;

        for (int index = 0; index < name.Length; index++)
        {
            if (!char.IsLetterOrDigit(name[index]))
            {
                name = string.Concat(name.AsSpan(0, index), "_", name.AsSpan(index + 1));
            }
        }

        return "__to" + name;
    }

    private static string Describe(LuaTypeRef typeRef) => typeRef switch
    {
        NamedTypeRef named => named.Name,
        GenericTypeRef generic => $"{generic.Name}<{string.Join(',', generic.Arguments.Select(Describe))}>",
        ArrayTypeRef array => $"{Describe(array.Element)}[]",
        MapTypeRef map => $"table<{Describe(map.Key)},{Describe(map.Value)}>",
        UnionTypeRef union => string.Join('|', union.Members.Select(Describe)),
        FunctionTypeRef => "fun",
        _ => "unknown"
    };
}
