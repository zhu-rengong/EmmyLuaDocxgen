namespace EmmyLuaDocxgen;

public sealed record LuaOverloadFunction : LuaNode
{
    public bool IsMethodCallWithImplicitSelf { get; init; }
    public List<LuaParameter> Parameters { get; init; } = [];
    public List<string> ReturnTypes { get; init; } = [];

    public override string Generate()
    {
        var paramsStr = LuaCallable.GenerateParameterList(Parameters, forAnnotation: true);
        var returnStr = ReturnTypes switch
        {
            [] => string.Empty,
            ["self"] => ": self",
            _ => $": {string.Join(", ", ReturnTypes)}"
        };

        return $"---@overload fun({paramsStr}){returnStr}";
    }
}
