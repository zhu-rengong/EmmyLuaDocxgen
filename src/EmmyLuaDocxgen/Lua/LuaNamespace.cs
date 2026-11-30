namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaNamespace
{
    public string Name { get; init; } = string.Empty;

    public List<LuaType> LuaTypes { get; init; } = [];
}
