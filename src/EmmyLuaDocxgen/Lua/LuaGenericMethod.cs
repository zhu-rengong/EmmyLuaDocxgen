using System.Text;

namespace EmmyLuaDocxgen.Lua;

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
