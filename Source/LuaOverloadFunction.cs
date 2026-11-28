namespace EmmyLuaDocxgen;

public sealed record LuaOverloadFunction : LuaNode
{
    public bool IsMethodCallWithImplicitSelf { get; init; }
    public List<LuaParameter> Parameters { get; init; } = [];
    public List<LuaReturnType> ReturnTypes { get; init; } = [];

    public override string Generate()
    {
        var paramsStr = LuaCallable.GenerateParameterList(Parameters, forAnnotation: true);
        var returnStr = ReturnTypes switch
        {
            [] => string.Empty,
            [{ Type: "self" }] => ": self",
            _ => $": {LuaCallable.GenerateReturnTypeList(ReturnTypes)}"
        };

        return $"---@overload fun({paramsStr}){returnStr}";
    }
}
