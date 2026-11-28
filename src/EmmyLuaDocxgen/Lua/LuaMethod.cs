namespace EmmyLuaDocxgen.Lua;

public sealed record LuaMethod : LuaCallable
{
    public override string Generate()
    {
        string separator = IsStatic ? "." : ":";
        string parameters = GenerateParameterList(Parameters);

        return Compose($"function CS.{ClassName}{separator}{Name}({parameters}) end");
    }
}
