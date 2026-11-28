namespace EmmyLuaDocxgen.Lua;

public sealed record LuaConstructor : LuaCallable
{
    public override string Generate()
    {
        string parameters = GenerateParameterList(Parameters);

        return Compose($"function CS.{ClassName}.__new({parameters}) end");
    }
}
