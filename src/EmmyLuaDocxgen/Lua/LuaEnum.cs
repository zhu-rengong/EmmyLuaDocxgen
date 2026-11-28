using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaEnumMember(string Name, string Value);

public sealed record LuaEnum : LuaType
{
    public List<LuaEnumMember> Members { get; init; } = [];

    public override string Generate()
    {
        string doc = new LuaDocBlock().Add(LuaDocTag.Enum(Name)).Generate();

        if (Members.Count == 0)
        {
            return $"{doc}\nCS.{Name} = {{}}";
        }

        var members = string.Join("\n", Members.Select(member => $"    {member.Name} = {member.Value},"));

        return $"{doc}\nCS.{Name} = {{\n{members}\n}}";
    }
}
