using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal static class SignatureBuilder
{
    private const string NilTypeName = "nil";

    public static List<LuaParameter> GenerateParameters(
        MethodBase method,
        TypeMapper typeMapper,
        int leadingGenericCount = 0)
    {
        var parameters = new List<LuaParameter>();
        HashSet<string> usedNames = new(StringComparer.Ordinal);

        for (int i = 0; i < leadingGenericCount; i++)
        {
            usedNames.Add($"generic{i}");
            parameters.Add(new LuaParameter($"generic{i}", new LuaNameType(TypeMapper.UserdataTypeName)));
        }

        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (parameter.IsOut)
            {
                continue;
            }

            bool isVariadic = TypeHelper.IsParamArray(parameter);
            LuaTypeExpr parameterType = typeMapper.MapRequired(
                isVariadic ? parameter.ParameterType.GetElementType()! : parameter.ParameterType);

            parameters.Add(new LuaParameter(
                AllocateName(LuaKeywords.Escape(parameter.Name ?? "arg"), usedNames),
                parameterType,
                parameter.IsOptional,
                isVariadic));
        }

        return parameters;
    }

    public static List<LuaReturnType> GenerateReturnTypes(MethodInfo method, TypeMapper typeMapper)
    {
        List<LuaReturnType> outReturnTypes = method.GetParameters()
            .Where(parameter => parameter.IsOut)
            .Select(parameter => new LuaReturnType(typeMapper.MapRequired(parameter.ParameterType), parameter.Name))
            .ToList();

        LuaTypeExpr? mainReturnType = typeMapper.MapType(method.ReturnType);

        if (outReturnTypes.Count == 0)
        {
            return mainReturnType is null ? [] : [new LuaReturnType(mainReturnType)];
        }

        return [new LuaReturnType(mainReturnType ?? new LuaNameType(NilTypeName)), .. outReturnTypes];
    }

    public static List<LuaGenericParameter> GenerateGenericParameters(MethodInfo method, TypeMapper typeMapper) =>
        GenerateGenericParameters(method.GetGenericArguments(), typeMapper);

    public static List<LuaGenericParameter> GenerateGenericParameters(
        IReadOnlyList<Type> genericArguments,
        TypeMapper typeMapper)
    {
        var parameters = new List<LuaGenericParameter>(genericArguments.Count);

        foreach (Type genericArgument in genericArguments)
        {
            parameters.Add(new LuaGenericParameter(
                typeMapper.GetGenericParameterName(genericArgument),
                GenerateGenericConstraint(genericArgument, typeMapper)));
        }

        return parameters;
    }

    private static LuaTypeExpr? GenerateGenericConstraint(Type genericArgument, TypeMapper typeMapper)
    {
        Type? baseConstraint = null;
        Type? interfaceConstraint = null;
        Type? genericParameterConstraint = null;

        foreach (Type constraint in genericArgument.GetGenericParameterConstraints())
        {
            if (constraint.IsClass)
            {
                baseConstraint ??= constraint;
            }
            else if (constraint.IsInterface)
            {
                interfaceConstraint ??= constraint;
            }
            else if (constraint.IsGenericParameter)
            {
                genericParameterConstraint ??= constraint;
            }
        }

        Type? selectedConstraint = baseConstraint ?? interfaceConstraint ?? genericParameterConstraint;

        if (selectedConstraint is not null)
        {
            return selectedConstraint.ContainsGenericParameters
                ? null
                : typeMapper.MapRequired(selectedConstraint);
        }

        if (genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
        {
            return new LuaNameType(TypeMapper.UserdataTypeName);
        }

        if (genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
        {
            return typeMapper.MapRequired(typeof(ValueType));
        }

        return null;
    }

    private static string AllocateName(string name, HashSet<string> usedNames)
    {
        string candidate = name;
        int suffix = 2;

        while (!usedNames.Add(candidate))
        {
            candidate = $"{name}{suffix++}";
        }

        return candidate;
    }
}
