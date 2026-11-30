namespace EmmyLuaDocxgen.Lua.Doc;

internal sealed class LuaDocBlock
{
    private readonly List<LuaDocLine> _lines = [];

    public IReadOnlyList<LuaDocLine> Lines => _lines;

    public LuaDocBlock Add(LuaDocLine line)
    {
        _lines.Add(line);

        return this;
    }

    public LuaDocBlock AddRange(IEnumerable<LuaDocLine> lines)
    {
        _lines.AddRange(lines);

        return this;
    }
}
