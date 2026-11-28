using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaDelegateAlias : LuaType
{
    public string Signature { get; init; } = string.Empty;

    public override string Generate() =>
        new LuaDocBlock().Add(LuaDocTag.Alias(Name, Signature)).Generate();
}
