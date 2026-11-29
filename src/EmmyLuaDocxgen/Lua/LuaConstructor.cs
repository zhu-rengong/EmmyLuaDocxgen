namespace EmmyLuaDocxgen.Lua;

public sealed record LuaConstructor : LuaCallable
{
    public LuaConstructor()
    {
        Name = "__new";
    }
}
