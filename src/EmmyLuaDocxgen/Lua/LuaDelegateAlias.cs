using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaDelegateAlias : LuaType
{
    public IReadOnlyList<string> GenericParameters { get; init; } = [];

    public LuaTypeExpr Signature { get; init; } = default!;

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaAliasTag(Name, GenericParameters, Signature));
}
