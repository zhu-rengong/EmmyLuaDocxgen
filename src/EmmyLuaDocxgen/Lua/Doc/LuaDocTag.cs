namespace EmmyLuaDocxgen.Lua.Doc;

public abstract record LuaDocLine
{
    public abstract string Generate();
}

public sealed record LuaDocText(string Text) : LuaDocLine
{
    public override string Generate() => $"--- {Text}";
}

public sealed record LuaDocTag(string Name, string? Content = null) : LuaDocLine
{
    public override string Generate() => Content is null ? $"---@{Name}" : $"---@{Name} {Content}";

    public static LuaDocTag Meta() => new("meta");

    public static LuaDocTag Deprecated() => new("deprecated");

    public static LuaDocTag Nodiscard() => new("nodiscard");

    public static LuaDocTag Async() => new("async");

    public static LuaDocTag Visibility(LuaAccessModifier accessModifier) => new(accessModifier.ToName());

    public static LuaDocTag Class(string name, IReadOnlyList<string> baseTypes) =>
        new("class", baseTypes.Count == 0 ? name : $"{name}: {string.Join(", ", baseTypes)}");

    public static LuaDocTag Enum(string name) => new("enum", name);

    public static LuaDocTag Alias(string name, string type) => new("alias", $"{name} {type}");

    public static LuaDocTag Field(string name, string type, LuaAccessModifier accessModifier) =>
        new("field", accessModifier.IsAnnotationRequired()
            ? $"{accessModifier.ToName()} {name} {type}"
            : $"{name} {type}");

    public static LuaDocTag Indexer(string keyType, string valueType) => new("field", $"[{keyType}] {valueType}");

    public static LuaDocTag Operator(string name, string? inputType, string resultType) =>
        new("operator", inputType is null ? $"{name}: {resultType}" : $"{name}({inputType}): {resultType}");

    public static LuaDocTag Generic(LuaGenericParameter genericParameter) =>
        genericParameter.Constraint is null
            ? new("generic", genericParameter.Name)
            : new("generic", $"{genericParameter.Name} : {genericParameter.Constraint}");

    public static LuaDocTag Overload(string signature) => new("overload", signature);

    public static LuaDocTag Param(LuaParameter parameter) =>
        parameter switch
        {
            { IsVariadic: true } => new("param", $"... {parameter.Type}"),
            { IsOptional: true } => new("param", $"{parameter.Name}? {parameter.Type}"),
            _ => new("param", $"{parameter.Name} {parameter.Type}")
        };

    public static LuaDocTag Return(LuaReturnType returnType) =>
        returnType.Name is null
            ? new("return", returnType.Type)
            : new("return", $"{returnType.Type} # {returnType.Name}");
}
