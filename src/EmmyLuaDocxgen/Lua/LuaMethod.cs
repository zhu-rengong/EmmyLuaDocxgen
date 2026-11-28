using System.Text;

namespace EmmyLuaDocxgen.Lua;

public record LuaMethod : LuaCallable
{
    public string ClassName { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsMethodCallWithImplicitSelf { get; init; }

    public bool IsAsync { get; init; }

    public LuaAccessModifier AccessModifier { get; init; } = LuaAccessModifier.Unknown;

    public List<LuaParameter> Parameters { get; init; } = [];

    public List<LuaOverloadFunction> Overloads { get; init; } = [];

    public List<LuaReturnType> ReturnTypes { get; init; } = [];

    public override string Generate()
    {
        StringBuilder lines = new();

        if (AccessModifier.IsAnnotationRequired())
        {
            lines.AppendLine($"---@{AccessModifier.ToName()}");
        }

        if (IsAsync)
        {
            lines.AppendLine("---@async");
        }

        foreach (var overload in Overloads)
        {
            lines.AppendLine(overload.Generate());
        }

        if (GenerateParamAnnotations(Parameters) is string { Length: > 0 } parameterAnnotations)
        {
            lines.AppendLine(parameterAnnotations);
        }

        if (GenerateReturnAnnotations(ReturnTypes) is string { Length: > 0 } returnAnnotations)
        {
            lines.AppendLine(returnAnnotations);
        }

        var parameters = GenerateParameterList(Parameters, forAnnotation: false);
        lines.AppendLine($"function CS.{ClassName}.{Name}({parameters}) end");

        return lines.ToString();
    }
}
