namespace EmmyLuaDocxgen.Lua;

public interface ILuaNode
{
    string Generate();
}

public abstract record LuaNode : ILuaNode
{
    public abstract string Generate();
}
