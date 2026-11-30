namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaConstructor : LuaCallable
{
    public LuaConstructor()
    {
        Name = "__new";
    }
}
