using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaDelegateAlias : LuaType
{
    public IReadOnlyList<string> GenericParameters { get; init; } = [];

    public required LuaTypeExpr Signature { get; init; }

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaAliasTag(Name, GenericParameters, Signature));
}
