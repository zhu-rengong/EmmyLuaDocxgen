using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua.Printing;

internal static class LuaDocPrinter
{
    public static void Print(LuaTextWriter writer, LuaDocBlock block)
    {
        foreach (var line in block.Lines)
        {
            writer.WriteLine(Format(line));
        }
    }

    private static string Format(LuaDocLine line) => line switch
    {
        LuaDocText text => $"--- {text.Text}",
        LuaMarkerTag markerTag => $"---@{GetMarkerName(markerTag.Marker)}",
        LuaVisibilityTag visibilityTag => $"---@{visibilityTag.AccessModifier.ToName()}",
        LuaClassTag classTag => FormatClass(classTag),
        LuaEnumTag enumTag => $"---@enum {enumTag.Name}",
        LuaAliasTag aliasTag => FormatAlias(aliasTag),
        LuaFieldTag fieldTag => FormatField(fieldTag),
        LuaIndexFieldTag indexFieldTag => FormatIndexField(indexFieldTag),
        LuaGenericTag genericTag => FormatGeneric(genericTag.Parameter),
        LuaOverloadTag overloadTag => $"---@overload {LuaTypePrinter.PrintFunction(overloadTag.Function)}",
        LuaParamTag paramTag => FormatParam(paramTag.Parameter),
        LuaReturnTag returnTag => FormatReturn(returnTag.ReturnType),
        LuaOperatorTag operatorTag => FormatOperator(operatorTag),
        _ => throw new ArgumentOutOfRangeException(nameof(line), line, null)
    };

    private static string GetMarkerName(LuaMarker marker) => marker switch
    {
        LuaMarker.Meta => "meta",
        LuaMarker.Deprecated => "deprecated",
        LuaMarker.Nodiscard => "nodiscard",
        LuaMarker.Async => "async",
        _ => throw new ArgumentOutOfRangeException(nameof(marker), marker, null)
    };

    private static string FormatClass(LuaClassTag classTag)
    {
        string genericParameters = classTag.GenericParameters.Count == 0
            ? string.Empty
            : $"<{string.Join(", ", classTag.GenericParameters)}>";
        string baseTypes = classTag.BaseTypes.Count == 0
            ? string.Empty
            : $": {string.Join(", ", classTag.BaseTypes.Select(baseType => LuaTypePrinter.Print(baseType, LuaTypePrecedence.Function)))}";

        return $"---@class {classTag.Name}{genericParameters}{baseTypes}";
    }

    private static string FormatAlias(LuaAliasTag aliasTag)
    {
        string genericParameters = aliasTag.GenericParameters.Count == 0
            ? string.Empty
            : $"<{string.Join(", ", aliasTag.GenericParameters)}>";

        return $"---@alias {aliasTag.Name}{genericParameters} {LuaTypePrinter.Print(aliasTag.Type, LuaTypePrecedence.Function)}";
    }

    private static string FormatField(LuaFieldTag fieldTag)
    {
        string type = LuaTypePrinter.Print(fieldTag.Type, LuaTypePrecedence.Function);

        return fieldTag.AccessModifier.IsAnnotationRequired()
            ? $"---@field {fieldTag.AccessModifier.ToName()} {fieldTag.Name} {type}"
            : $"---@field {fieldTag.Name} {type}";
    }

    private static string FormatIndexField(LuaIndexFieldTag indexFieldTag) =>
        $"---@field [{LuaTypePrinter.Print(indexFieldTag.KeyType, LuaTypePrecedence.Union)}] "
        + LuaTypePrinter.Print(indexFieldTag.ValueType, LuaTypePrecedence.Function);

    private static string FormatGeneric(LuaGenericParameter parameter) => parameter.Constraint is null
        ? $"---@generic {parameter.Name}"
        : $"---@generic {parameter.Name} : {LuaTypePrinter.Print(parameter.Constraint, LuaTypePrecedence.Function)}";

    private static string FormatParam(LuaParameter parameter) => parameter switch
    {
        { IsVariadic: true } => $"---@param ... {LuaTypePrinter.Print(parameter.Type, LuaTypePrecedence.Function)}",
        { IsOptional: true } => $"---@param {parameter.Name}? {LuaTypePrinter.Print(parameter.Type, LuaTypePrecedence.Function)}",
        _ => $"---@param {parameter.Name} {LuaTypePrinter.Print(parameter.Type, LuaTypePrecedence.Function)}"
    };

    private static string FormatReturn(LuaReturnType returnType)
    {
        string type = LuaTypePrinter.Print(returnType.Type, LuaTypePrecedence.Function);

        return returnType.Name is null ? $"---@return {type}" : $"---@return {type} # {returnType.Name}";
    }

    private static string FormatOperator(LuaOperatorTag operatorTag)
    {
        string resultType = LuaTypePrinter.Print(operatorTag.ResultType, LuaTypePrecedence.Function);

        return operatorTag.InputType is null
            ? $"---@operator {operatorTag.Operator}: {resultType}"
            : $"---@operator {operatorTag.Operator}({LuaTypePrinter.Print(operatorTag.InputType, LuaTypePrecedence.Function)}): {resultType}";
    }
}
