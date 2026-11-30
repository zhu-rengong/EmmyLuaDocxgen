using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaEnumMember(string Name, string Value);

internal sealed record LuaEnum : LuaType
{
    public List<LuaEnumMember> Members { get; init; } = [];

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaEnumTag(Name));
}
