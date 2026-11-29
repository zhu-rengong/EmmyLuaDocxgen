namespace EmmyLuaDocxgen.Lua.Printing;

internal static class LuaTypePrinter
{
    public static string Print(LuaTypeExpr type, LuaTypePrecedence minimumPrecedence)
    {
        string text = PrintCore(type);

        return type.Precedence < minimumPrecedence ? $"({text})" : text;
    }

    public static string PrintFunction(LuaFunctionType function)
    {
        string parameters = string.Join(", ", function.Parameters.Select(PrintFunctionParameter));
        string returnTypes = function.ReturnTypes.Count == 0
            ? string.Empty
            : $": {string.Join(", ", function.ReturnTypes.Select(returnType => Print(returnType.Type, LuaTypePrecedence.Atom)))}";

        return $"fun({parameters}){returnTypes}";
    }

    public static string PrintArgumentList(IReadOnlyList<LuaParameter> parameters) =>
        string.Join(", ", parameters.Select(parameter => parameter.IsVariadic ? "..." : parameter.Name));

    private static string PrintCore(LuaTypeExpr type) => type switch
    {
        LuaNameType nameType => nameType.Name,
        LuaUnionType unionType => string.Join(
            " | ",
            unionType.Members.Select(member => Print(member, LuaTypePrecedence.Union))),
        LuaArrayType arrayType => $"{Print(arrayType.ElementType, LuaTypePrecedence.Array)}[]",
        LuaTableType tableType =>
            $"{{ [{Print(tableType.KeyType, LuaTypePrecedence.Union)}]: {Print(tableType.ValueType, LuaTypePrecedence.Union)} }}",
        LuaGenericType genericType =>
            $"{genericType.Name}<{string.Join(", ", genericType.Arguments.Select(argument => Print(argument, LuaTypePrecedence.Function)))}>",
        LuaFunctionType functionType => PrintFunction(functionType),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    private static string PrintFunctionParameter(LuaParameter parameter) => parameter switch
    {
        { IsVariadic: true } => $"...: {Print(parameter.Type, LuaTypePrecedence.Union)}",
        { IsOptional: true } => $"{parameter.Name}?: {Print(parameter.Type, LuaTypePrecedence.Union)}",
        _ => $"{parameter.Name}: {Print(parameter.Type, LuaTypePrecedence.Union)}"
    };
}
