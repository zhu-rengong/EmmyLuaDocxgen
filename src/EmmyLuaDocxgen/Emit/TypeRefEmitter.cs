using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Emit;

internal static class TypeRefEmitter
{
    public static string Print(LuaTypeRef type) => type switch
    {
        NamedTypeRef named => named.Name,
        ArrayTypeRef array => $"{Wrap(array.Element)}[]",
        MapTypeRef map => $"table<{Print(map.Key)}, {Print(map.Value)}>",
        UnionTypeRef union => string.Join(" | ", union.Members.Select(Wrap)),
        GenericTypeRef generic => PrintGeneric(generic),
        FunctionTypeRef function => PrintFunction(function),
        _ => LuaTypeRef.Any.Name
    };

    public static string PrintFunction(FunctionTypeRef function)
    {
        string parameters = string.Join(", ", function.Parameters.Select(PrintParameter));

        return function.Returns.Count == 0
            ? $"fun({parameters})"
            : $"fun({parameters}): {string.Join(", ", function.Returns.Select(Print))}";
    }

    public static string PrintSignature(
        IReadOnlyList<ParameterModel> parameters,
        IReadOnlyList<ReturnModel> returns)
    {
        string parameterList = string.Join(", ", parameters.Select(PrintParameter));

        return returns.Count == 0
            ? $"fun({parameterList})"
            : $"fun({parameterList}): {string.Join(", ", returns.Select(returnModel => Print(returnModel.Type)))}";
    }

    public static string PrintArgumentList(IReadOnlyList<ParameterModel> parameters) =>
        string.Join(", ", parameters.Select(parameter =>
            parameter.IsVariadic ? "..." : LuaKeywords.EscapeIfKeyword(parameter.Name)));

    private static string PrintGeneric(GenericTypeRef generic)
    {
        if (generic.Arguments.Count == 0)
        {
            return generic.Name;
        }

        return $"{generic.Name}<{string.Join(", ", generic.Arguments.Select(Print))}>";
    }

    private static string PrintParameter(ParameterModel parameter)
    {
        if (parameter.IsVariadic)
        {
            return $"...: {Print(parameter.Type)}";
        }

        string suffix = parameter.IsOptional ? "?" : string.Empty;

        return $"{parameter.Name}{suffix}: {Print(parameter.Type)}";
    }

    private static string Wrap(LuaTypeRef type) => type is UnionTypeRef or FunctionTypeRef
        ? $"({Print(type)})"
        : Print(type);
}
