using System.Text;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaClass : LuaType
{
    public string? BaseType { get; init; }

    public List<LuaField> Fields { get; init; } = [];

    public List<LuaOperator> Operators { get; init; } = [];

    public List<LuaMethod> Methods { get; init; } = [];

    public List<LuaConstructor> Constructors { get; init; } = [];

    public override string Generate()
    {
        var lines = new StringBuilder();

        lines.AppendLine($"---@class {Name}{(BaseType != null ? $": {BaseType}" : "")}");

        foreach (var field in Fields)
        {
            lines.AppendLine(field.Generate());
        }

        foreach (var luaOperator in Operators)
        {
            lines.AppendLine(luaOperator.Generate());
        }

        lines.AppendLine($"CS.{Name} = {{}}");
        lines.AppendLine();

        foreach (var method in Methods)
        {
            lines.AppendLine(method.Generate());
        }

        foreach (var constructor in Constructors)
        {
            lines.AppendLine(constructor.Generate());
        }

        return lines.ToString();
    }
}
