namespace EmmyLuaDocxgen.Lua;

public sealed record LuaMethod : LuaCallable
{
    public override string Generate()
    {
        string parameters = GenerateParameterList(Parameters);

        return Compose($"function CS.{ClassName}.{Name}({parameters}) end");
    }
}
