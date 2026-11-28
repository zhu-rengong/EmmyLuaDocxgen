using System.Text;
using EmmyLuaDocxgen.Extensions;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaEnumMember(string Name, string Value);

public sealed record LuaEnum : LuaType
{
    public List<LuaEnumMember> Members { get; init; } = [];

    public override string Generate()
    {
        var members = string.Join(",\n", Members.Select(member => $"{member.Name} = {member.Value}".Tab(4)));
        StringBuilder lines = new();
        lines.AppendLine($"---@enum {Name}");
        lines.AppendLine($"CS.{Name} = {{");
        lines.AppendLine(members);
        lines.AppendLine("}");
        return lines.ToString();
    }
}
