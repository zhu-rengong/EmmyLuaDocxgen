using System.Text;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaNamespace : LuaNode
{
    public string Name { get; init; } = string.Empty;

    public List<LuaType> LuaTypes { get; init; } = [];

    public override string Generate()
    {
        string header = $"---Namespace: {(string.IsNullOrEmpty(Name) ? "-" : Name)}";
        string content = string.Concat(LuaTypes.Select(type => $"\n{type.Generate()}"));
        StringBuilder lines = new(header.Length + content.Length + 32);

        lines.AppendLine(header);
        lines.Append(content);

        return lines.ToString();
    }
}
