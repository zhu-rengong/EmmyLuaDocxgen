using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

internal abstract record LuaCallable
{
    public string Name { get; init; } = string.Empty;

    public bool IsAsync { get; init; }

    public bool IsNodiscard { get; init; }

    public bool IsDeprecated { get; init; }

    public LuaAccessModifier AccessModifier { get; init; } = LuaAccessModifier.Unknown;

    public List<LuaGenericParameter> GenericParameters { get; init; } = [];

    public List<LuaParameter> Parameters { get; init; } = [];

    public List<LuaReturnType> ReturnTypes { get; init; } = [];

    public List<LuaFunctionType> Overloads { get; init; } = [];

    public LuaDocBlock CreateDocBlock()
    {
        var block = new LuaDocBlock();

        if (AccessModifier.IsAnnotationRequired())
        {
            block.Add(new LuaVisibilityTag(AccessModifier));
        }

        if (IsDeprecated)
        {
            block.Add(new LuaMarkerTag(LuaMarker.Deprecated));
        }

        if (IsNodiscard)
        {
            block.Add(new LuaMarkerTag(LuaMarker.Nodiscard));
        }

        if (IsAsync)
        {
            block.Add(new LuaMarkerTag(LuaMarker.Async));
        }

        block.AddRange(GenericParameters.Select(parameter => new LuaGenericTag(parameter)));
        block.AddRange(Overloads.Select(function => new LuaOverloadTag(function)));
        block.AddRange(Parameters.Select(parameter => new LuaParamTag(parameter)));
        block.AddRange(ReturnTypes.Select(returnType => new LuaReturnTag(returnType)));

        return block;
    }
}
