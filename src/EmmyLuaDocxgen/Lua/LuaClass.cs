using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaClass : LuaType
{
    public IReadOnlyList<string> BaseTypes { get; init; } = [];

    public bool IsDeprecated { get; init; }

    public List<LuaDocTag> Fields { get; init; } = [];

    public List<LuaDocTag> Indexers { get; init; } = [];

    public List<LuaDocTag> Operators { get; init; } = [];

    public List<LuaMethod> Methods { get; init; } = [];

    public List<LuaConstructor> Constructors { get; init; } = [];

    public override string Generate()
    {
        var block = new LuaDocBlock();

        if (IsDeprecated)
        {
            block.Add(LuaDocTag.Deprecated());
        }

        block.Add(LuaDocTag.Class(Name, BaseTypes));
        block.AddRange(Fields);
        block.AddRange(Indexers);
        block.AddRange(Operators);

        var members = new List<string>(Methods.Count + Constructors.Count + 1)
        {
            $"{block.Generate()}\nCS.{Name} = {{}}"
        };

        members.AddRange(Methods.Select(method => method.Generate()));
        members.AddRange(Constructors.Select(constructor => constructor.Generate()));

        return string.Join("\n\n", members);
    }
}
