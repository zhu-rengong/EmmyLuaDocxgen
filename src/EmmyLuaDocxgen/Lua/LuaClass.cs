using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaClass : LuaType
{
    public IReadOnlyList<string> GenericParameters { get; init; } = [];

    public IReadOnlyList<LuaTypeExpr> BaseTypes { get; init; } = [];

    public bool IsDeprecated { get; init; }

    public List<LuaFieldTag> Fields { get; init; } = [];

    public List<LuaIndexFieldTag> Indexers { get; init; } = [];

    public List<LuaOperatorTag> Operators { get; init; } = [];

    public List<LuaMethod> Methods { get; init; } = [];

    public List<LuaConstructor> Constructors { get; init; } = [];

    public LuaDocBlock CreateDocBlock()
    {
        var block = new LuaDocBlock();

        if (IsDeprecated)
        {
            block.Add(new LuaMarkerTag(LuaMarker.Deprecated));
        }

        block.Add(new LuaClassTag(Name, GenericParameters, BaseTypes));
        block.AddRange(Fields);
        block.AddRange(Indexers);
        block.AddRange(Operators);

        foreach (var constructor in Constructors)
        {
            block.Add(new LuaOverloadTag(new LuaFunctionType(constructor.Parameters, constructor.ReturnTypes)));
            block.AddRange(constructor.Overloads.Select(overload => new LuaOverloadTag(overload)));
        }

        return block;
    }
}

internal sealed record LuaClassStub : LuaType
{
    public IReadOnlyList<string> GenericParameters { get; init; } = [];

    public LuaDocBlock CreateDocBlock() => new LuaDocBlock().Add(new LuaClassTag(Name, GenericParameters, []));
}
