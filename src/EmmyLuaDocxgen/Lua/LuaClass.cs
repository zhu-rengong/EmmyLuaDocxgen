using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaClass : LuaType
{
    public IReadOnlyList<string> BaseTypes { get; init; } = [];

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

        block.Add(new LuaClassTag(Name, BaseTypes));
        block.AddRange(Fields);
        block.AddRange(Indexers);
        block.AddRange(Operators);

        return block;
    }
}
