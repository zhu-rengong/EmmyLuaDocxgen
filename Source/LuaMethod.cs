using System.Text;

namespace EmmyLuaDocxgen;

public record LuaMethod : LuaCallable
{
    public string ClassName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool IsMethodCallWithImplicitSelf { get; init; }
    public bool IsAsync { get; init; }
    public LuaAccessModifier AccessModifier { get; init; } = LuaAccessModifier.Unknown;
    public List<LuaParameter> Parameters { get; init; } = [];
    public List<LuaOverloadFunction> Overloads { get; init; } = [];
    public List<string> ReturnTypes { get; init; } = [];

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

        if (GenerateParamAnnotations(Parameters) is string { Length: > 0 } paramAnnotations)
        {
            lines.AppendLine(paramAnnotations);
        }

        foreach (var returnType in ReturnTypes)
        {
            lines.AppendLine($"---@return {returnType}");
        }

        var paramsStr = GenerateParameterList(Parameters, forAnnotation: false);
        lines.AppendLine($"function CS.{ClassName}.{Name}({paramsStr}) end");

        return lines.ToString();
    }
}
