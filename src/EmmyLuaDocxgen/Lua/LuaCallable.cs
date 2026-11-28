using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaGenericParameter(string Name, string? Constraint);

public sealed record LuaParameter(string Name, string Type, bool IsOptional = false, bool IsVariadic = false);

public sealed record LuaReturnType(string Type, string? Name = null);

public abstract record LuaCallable : LuaNode
{
    public string ClassName { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsStatic { get; init; }

    public bool IsAsync { get; init; }

    public bool IsNodiscard { get; init; }

    public bool IsDeprecated { get; init; }

    public LuaAccessModifier AccessModifier { get; init; } = LuaAccessModifier.Unknown;

    public List<LuaGenericParameter> GenericParameters { get; init; } = [];

    public List<LuaParameter> Parameters { get; init; } = [];

    public List<LuaReturnType> ReturnTypes { get; init; } = [];

    public List<LuaOverloadFunction> Overloads { get; init; } = [];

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

    public static string GenerateReturnTypeList(IReadOnlyList<LuaReturnType> returnTypes) =>
        string.Join(", ", returnTypes.Select(returnType => returnType.Type));

    protected LuaDocBlock GenerateDocBlock()
    {
        var block = new LuaDocBlock();

        if (AccessModifier.IsAnnotationRequired())
        {
            block.Add(LuaDocTag.Visibility(AccessModifier));
        }

        if (IsDeprecated)
        {
            block.Add(LuaDocTag.Deprecated());
        }

        if (IsNodiscard)
        {
            block.Add(LuaDocTag.Nodiscard());
        }

        if (IsAsync)
        {
            block.Add(LuaDocTag.Async());
        }

        block.AddRange(GenericParameters.Select(LuaDocTag.Generic));
        block.AddRange(Overloads.Select(overload => LuaDocTag.Overload(overload.GenerateSignature())));
        block.AddRange(Parameters.Select(LuaDocTag.Param));
        block.AddRange(ReturnTypes.Select(LuaDocTag.Return));

        return block;
    }

    protected string Compose(string declaration)
    {
        string doc = GenerateDocBlock().Generate();

        return doc.Length == 0 ? declaration : $"{doc}\n{declaration}";
    }
}
