namespace EmmyLuaDocxgen.Lua;

public abstract record LuaType : LuaNode
{
    public string Name { get; init; } = string.Empty;
}
