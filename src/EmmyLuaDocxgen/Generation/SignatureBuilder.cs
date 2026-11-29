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
        bool prependGenericArgs = false)
    {
        var parameters = new List<LuaParameter>();

        if (prependGenericArgs)
        {
            for (int i = 0; i < method.GetGenericArguments().Length; i++)
            {
                parameters.Add(new LuaParameter($"generic{i}", new LuaNameType(TypeMapper.UserdataTypeName)));
            }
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

    public static List<LuaGenericParameter> GenerateGenericParameters(
        MethodInfo method,
        TypeMapper typeMapper,
        bool checkGeneric = true)
    {
        if (checkGeneric && !TypeHelper.IsSupportedGenericMethod(method))
        {
            return [];
        }

        return method.GetGenericArguments()
            .Select(genericArgument => new LuaGenericParameter(
                genericArgument.Name,
                GenerateGenericConstraint(genericArgument, typeMapper)))
            .ToList();
    }

    private static LuaTypeExpr? GenerateGenericConstraint(Type genericArgument, TypeMapper typeMapper)
    {
        foreach (Type constraint in genericArgument.GetGenericParameterConstraints())
        {
            if (constraint.IsClass)
            {
                return new LuaNameType(typeMapper.GetQualifiedTypeName(constraint));
            }
        }

        return genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint)
            ? new LuaNameType(TypeMapper.UserdataTypeName)
            : null;
    }

    private static string EscapeLuaKeyword(string name) => LuaKeywords.Contains(name) ? $"__{name}__" : name;
}
