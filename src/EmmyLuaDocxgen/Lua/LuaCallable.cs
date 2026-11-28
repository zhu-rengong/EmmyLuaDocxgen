using System.Text;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaGenericParameter(string Name, string? Constraint);

public sealed record LuaParameter(string Name, string Type, bool IsOptional = false, bool IsVariadic = false);

public sealed record LuaReturnType(string Type, string? Name = null);

public abstract record LuaCallable : LuaNode
{
    public static string GenerateParameterList(IReadOnlyList<LuaParameter> parameters, bool forAnnotation = false)
    {
        return string.Join(", ", parameters.Select(parameter =>
        {
            if (forAnnotation)
            {
                return parameter switch
                {
                    { IsVariadic: true } => $"...: {parameter.Type}",
                    { IsOptional: true } => $"{parameter.Name}?: {parameter.Type}",
                    _ => $"{parameter.Name}: {parameter.Type}"
                };
            }

            return parameter.IsVariadic ? "..." : parameter.Name;
        }));
    }

    public static string GenerateParamAnnotations(IReadOnlyList<LuaParameter> parameters)
    {
        StringBuilder lines = new();

        for (int i = 0; i < parameters.Count; i++)
        {
            LuaParameter parameter = parameters[i];
            string annotation = parameter.IsOptional
                ? $"---@param {parameter.Name}? {parameter.Type}"
                : (
                    parameter.IsVariadic
                        ? $"---@param ... {parameter.Type}"
                        : $"---@param {parameter.Name} {parameter.Type}"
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
        string.Join(", ", returnTypes.Select(returnType => returnType.Type));

    public static string GenerateGenericAnnotations(IReadOnlyList<LuaGenericParameter> genericParameters)
    {
        StringBuilder lines = new();

        for (int i = 0; i < genericParameters.Count; i++)
        {
            LuaGenericParameter parameter = genericParameters[i];
            string annotation = parameter.Constraint is not null
                ? $"---@generic {parameter.Name} : {parameter.Constraint}"
                : $"---@generic {parameter.Name}";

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
