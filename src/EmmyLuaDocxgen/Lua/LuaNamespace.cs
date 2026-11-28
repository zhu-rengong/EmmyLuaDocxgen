namespace EmmyLuaDocxgen.Lua;

public sealed record LuaNamespace : LuaNode
{
    public string Name { get; init; } = string.Empty;

    public List<LuaType> LuaTypes { get; init; } = [];

    public override string Generate() => string.Join("\n\n", LuaTypes.Select(type => type.Generate()));
}
