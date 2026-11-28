using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal static class SignatureBuilder
{
    private const string UserdataTypeName = "userdata";

    private static readonly HashSet<string> LuaKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "if",
        "in", "local", "nil", "not", "or", "repeat", "return", "then", "true", "until", "while"
    };

    public static List<LuaParameter> GenerateParameters(
        MethodBase method,
        TypeMapper typeMapper,
        bool considerOpPrec = false,
        bool prependGenericArgs = false)
    {
        var parameters = new List<LuaParameter>();

        if (prependGenericArgs)
        {
            for (int i = 0; i < method.GetGenericArguments().Length; i++)
            {
                parameters.Add(new LuaParameter(Name: $"generic{i}", Type: UserdataTypeName));
            }
        }

        parameters.AddRange(
            method.GetParameters()
                .Where(parameter => !parameter.IsOut)
                .Select(parameter =>
                {
                    var isVariadic = TypeHelper.IsParamArray(parameter);
                    var parameterType = typeMapper.MapToLuaType(
                        isVariadic
                            ? parameter.ParameterType.GetElementType()!
                            : parameter.ParameterType,
                        considerOpPrec ? LuaTypePrecedence.Union : LuaTypePrecedence.Function);

                    return new LuaParameter(
                        EscapeLuaKeyword(parameter.Name ?? "arg"),
                        parameterType,
                        parameter.IsOptional,
                        isVariadic
                    );
                }));

        return parameters;
    }

    public static List<LuaReturnType> GenerateReturnTypes(
        MethodInfo method,
        TypeMapper typeMapper,
        LuaTypePrecedence mainPrecedence = LuaTypePrecedence.Function)
    {
        List<LuaReturnType> outReturnTypes = method.GetParameters()
            .Where(parameter => parameter.IsOut)
            .Select(parameter => new LuaReturnType(typeMapper.MapToLuaType(parameter.ParameterType, LuaTypePrecedence.Atom), parameter.Name))
            .ToList();

        string mainReturnType = typeMapper.MapToLuaType(method.ReturnType, mainPrecedence);

        if (outReturnTypes.Count == 0)
        {
            return mainReturnType == TypeMapper.Void ? [] : [new LuaReturnType(mainReturnType)];
        }

        return [new LuaReturnType(mainReturnType == TypeMapper.Void ? "nil" : mainReturnType), .. outReturnTypes];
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

    private static string? GenerateGenericConstraint(Type genericArgument, TypeMapper typeMapper)
    {
        foreach (Type constraint in genericArgument.GetGenericParameterConstraints())
        {
            if (constraint.IsClass)
            {
                return typeMapper.GetQualifiedTypeName(constraint);
            }
        }

        return genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint)
            ? UserdataTypeName
            : null;
    }

    private static string EscapeLuaKeyword(string name) => LuaKeywords.Contains(name) ? $"__{name}__" : name;
}
