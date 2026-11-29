using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaEnumMember(string Name, string Value);

public sealed record LuaEnum : LuaType
{
    public List<LuaEnumMember> Members { get; init; } = [];

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaEnumTag(Name));
}
