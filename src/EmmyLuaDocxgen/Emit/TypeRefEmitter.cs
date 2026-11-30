using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Emit;

internal enum TypePrecedence
{
    Function,
    Union,
    Array,
    Atom
}

internal static class TypeRefEmitter
{
    public static string Print(LuaTypeRef type, TypePrecedence minimum = TypePrecedence.Function)
    {
        string text = PrintCore(type);

        return PrecedenceOf(type) < minimum ? $"({text})" : text;
    }

    public static string PrintFunction(FunctionTypeRef function)
    {
        string parameters = string.Join(", ", function.Parameters.Select(PrintFunctionParameter));
        string returnTypes = function.Returns.Count == 0
            ? string.Empty
            : $": {string.Join(", ", function.Returns.Select(returnType => Print(returnType, TypePrecedence.Atom)))}";

        return $"fun({parameters}){returnTypes}";
    }

    public static string PrintArgumentList(IReadOnlyList<ParameterModel> parameters) =>
        string.Join(", ", parameters.Select(parameter => parameter.IsVariadic ? "..." : parameter.Name));

    private static string PrintCore(LuaTypeRef type) => type switch
    {
        NamedTypeRef named => named.Name,
        UnionTypeRef union => string.Join(
            " | ",
            union.Members.Select(member => Print(member, TypePrecedence.Union))),
        ArrayTypeRef array => $"{Print(array.Element, TypePrecedence.Array)}[]",
        GenericTypeRef generic =>
            $"{generic.Name}<{string.Join(", ", generic.Arguments.Select(argument => Print(argument, TypePrecedence.Function)))}>",
        FunctionTypeRef function => PrintFunction(function),
        _ => LuaTypeRef.Any.Name
    };

    private static string PrintFunctionParameter(ParameterModel parameter) => parameter switch
    {
        { IsVariadic: true } => $"...: {Print(parameter.Type, TypePrecedence.Union)}",
        { IsOptional: true } => $"{parameter.Name}?: {Print(parameter.Type, TypePrecedence.Union)}",
        _ => $"{parameter.Name}: {Print(parameter.Type, TypePrecedence.Union)}"
    };

    private static TypePrecedence PrecedenceOf(LuaTypeRef type) => type switch
    {
        FunctionTypeRef => TypePrecedence.Function,
        UnionTypeRef => TypePrecedence.Union,
        ArrayTypeRef => TypePrecedence.Array,
        _ => TypePrecedence.Atom
    };
}
