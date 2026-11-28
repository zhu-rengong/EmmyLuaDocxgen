using System.Text;

namespace EmmyLuaDocxgen;

public sealed record LuaGenericParameter(string Name, string? Constraint);

public sealed record LuaParameter(string Name, string Type, bool IsOptional = false, bool IsVariadic = false);

public sealed record LuaReturnType(string Type, string? Name = null);

public abstract record LuaCallable : LuaNode
{
    public static string GenerateParameterList(IReadOnlyList<LuaParameter> parameters, bool forAnnotation = false)
    {
        return string.Join(", ", parameters.Select(p =>
        {
            if (forAnnotation)
            {
                return p switch
                {
                    { IsVariadic: true } => $"...: {p.Type}",
                    { IsOptional: true } => $"{p.Name}?: {p.Type}",
                    _ => $"{p.Name}: {p.Type}"
                };
            }
            return p.IsVariadic ? "..." : p.Name;
        }));
    }

    public static string GenerateParamAnnotations(IReadOnlyList<LuaParameter> parameters)
    {
        StringBuilder lines = new();

        for (int i = 0; i < parameters.Count; i++)
        {
            LuaParameter param = parameters[i];
            string annotation = param.IsOptional
                ? $"---@param {param.Name}? {param.Type}"
                : (
                    param.IsVariadic
                        ? $"---@param ... {param.Type}"
                        : $"---@param {param.Name} {param.Type}"
                );

            if (i == parameters.Count - 1)
            {
                lines.Append(annotation);
            }
            else
            {
                lines.AppendLine(annotation);
            }
        }

        return lines.ToString();
    }

    public static string GenerateReturnAnnotations(IReadOnlyList<LuaReturnType> returnTypes)
    {
        StringBuilder lines = new();

        for (int i = 0; i < returnTypes.Count; i++)
        {
            LuaReturnType returnType = returnTypes[i];
            string annotation = returnType.Name is null
                ? $"---@return {returnType.Type}"
                : $"---@return {returnType.Type} # {returnType.Name}";

            if (i == returnTypes.Count - 1)
            {
                lines.Append(annotation);
            }
            else
            {
                lines.AppendLine(annotation);
            }
        }

        return lines.ToString();
    }

    public static string GenerateReturnTypeList(IReadOnlyList<LuaReturnType> returnTypes) =>
        string.Join(", ", returnTypes.Select(t => t.Type));

    public static string GenerateGenericAnnotations(IReadOnlyList<LuaGenericParameter> genericParameters)
    {
        StringBuilder lines = new();

        for (int i = 0; i < genericParameters.Count; i++)
        {
            LuaGenericParameter param = genericParameters[i];
            string annotation = param.Constraint is not null
                ? $"---@generic {param.Name} : {param.Constraint}"
                : $"---@generic {param.Name}";

            if (i == genericParameters.Count - 1)
            {
                lines.Append(annotation);
            }
            else
            {
                lines.AppendLine(annotation);
            }
        }

        return lines.ToString();
    }
}
