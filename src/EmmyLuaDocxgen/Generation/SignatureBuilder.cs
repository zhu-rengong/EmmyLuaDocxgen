using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal static class SignatureBuilder
{
    private const string NilTypeName = "nil";

    private static readonly HashSet<string> LuaKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "if",
        "in", "local", "nil", "not", "or", "repeat", "return", "then", "true", "until", "while"
    };

    public static List<LuaParameter> GenerateParameters(
        MethodBase method,
        TypeMapper typeMapper,
        int leadingGenericCount = 0)
    {
        var parameters = new List<LuaParameter>();

        for (int i = 0; i < leadingGenericCount; i++)
        {
            parameters.Add(new LuaParameter($"generic{i}", new LuaNameType(TypeMapper.UserdataTypeName)));
        }

        parameters.AddRange(
            method.GetParameters()
                .Where(parameter => !parameter.IsOut)
                .Select(parameter =>
                {
                    var isVariadic = TypeHelper.IsParamArray(parameter);
                    var parameterType = typeMapper.MapRequired(
                        isVariadic ? parameter.ParameterType.GetElementType()! : parameter.ParameterType);

                    return new LuaParameter(
                        EscapeLuaKeyword(parameter.Name ?? "arg"),
                        parameterType,
                        parameter.IsOptional,
                        isVariadic);
                }));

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

    private static string EscapeLuaKeyword(string name) => LuaKeywords.Contains(name) ? $"__{name}__" : name;
}
