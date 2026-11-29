using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaDelegateAlias : LuaType
{
    public LuaTypeExpr Signature { get; init; } = default!;

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaAliasTag(Name, Signature));
}
