using System.Text;

namespace EmmyLuaDocxgen;

public sealed record LuaGenericMethod : LuaMethod
{
    public List<LuaGenericParameter> GenericParameters { get; init; } = [];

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

        if (GenerateGenericAnnotations(GenericParameters) is string { Length: > 0 } genericAnnotations)
        {
            lines.AppendLine(genericAnnotations);
        }

        if (GenerateParamAnnotations(Parameters) is string { Length: > 0 } paramAnnotations)
        {
            lines.AppendLine(paramAnnotations);
        }

        if (GenerateReturnAnnotations(ReturnTypes) is string { Length: > 0 } returnAnnotations)
        {
            lines.AppendLine(returnAnnotations);
        }

        var paramsStr = GenerateParameterList(Parameters, forAnnotation: false);
        lines.AppendLine($"function CS.{ClassName}.{Name}({paramsStr}) end");

        return lines.ToString();
    }
}
