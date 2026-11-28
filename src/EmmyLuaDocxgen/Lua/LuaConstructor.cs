using System.Text;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaConstructor : LuaCallable
{
    public string ClassName { get; init; } = string.Empty;

    public LuaAccessModifier AccessModifier { get; init; } = LuaAccessModifier.Unknown;

    public List<LuaParameter> Parameters { get; init; } = [];

    public List<LuaOverloadFunction> Overloads { get; init; } = [];

    public override string Generate()
    {
        StringBuilder lines = new();

        lines.AppendLine("do");

        if (AccessModifier.IsAnnotationRequired())
        {
            lines.AppendLine($"---@{AccessModifier.ToName()}");
        }

        foreach (var overload in Overloads)
        {
            lines.AppendLine(overload.Generate());
        }

        if (GenerateParamAnnotations(Parameters) is string { Length: > 0 } paramAnnotations)
        {
            lines.AppendLine(paramAnnotations);
        }

        lines.AppendLine($"---@return {ClassName}");

        var parameters = GenerateParameterList(Parameters, forAnnotation: false);
        lines.AppendLine($"local __ctor = function({parameters}) end");
        lines.AppendLine($"CS.{ClassName} = __ctor");
        lines.AppendLine($"CS.{ClassName}.__new = __ctor");
        lines.Append("end");

        return lines.ToString();
    }
}
