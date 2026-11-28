namespace EmmyLuaDocxgen.Lua;

public sealed record LuaOverloadFunction : LuaNode
{
    public List<LuaParameter> Parameters { get; init; } = [];

    public List<LuaReturnType> ReturnTypes { get; init; } = [];

    public string GenerateSignature()
    {
        var parameters = LuaCallable.GenerateParameterList(Parameters, forAnnotation: true);
        var returnList = ReturnTypes switch
        {
            [] => string.Empty,
            [{ Type: "self" }] => ": self",
            _ => $": {LuaCallable.GenerateReturnTypeList(ReturnTypes)}"
        };

        return $"fun({parameters}){returnList}";
    }

    public override string Generate() => GenerateSignature();
}
