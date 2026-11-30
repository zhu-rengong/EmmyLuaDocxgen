namespace EmmyLuaDocxgen.Lua;

internal abstract record LuaType
{
    public string Name { get; init; } = string.Empty;
}
