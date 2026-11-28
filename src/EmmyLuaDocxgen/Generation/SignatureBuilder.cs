using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal static class SignatureBuilder
{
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
            parameters.AddRange(
                method.GetGenericArguments()
                    .Select(genericArgument => new LuaParameter(
                        Name: $"__genericMethodMaker_{genericArgument.Name}",
                        Type: genericArgument.Name,
                        IsOptional: false,
                        IsVariadic: false)));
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
            .Select(genericArgument =>
            {
                Type[] constraints = genericArgument.GetGenericParameterConstraints();

                string? constraint = null;
                if (constraints.Length > 0)
                {
                    constraint = string.Join(", ", constraints.Select(typeMapper.GetQualifiedTypeName));
                }
                else if (genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
                {
                    constraint = typeMapper.GetQualifiedTypeName(typeof(object));
                }

                return new LuaGenericParameter(genericArgument.Name, constraint);
            })
            .ToList();
    }

    private static string EscapeLuaKeyword(string name) => LuaKeywords.Contains(name) ? $"__{name}__" : name;
}
