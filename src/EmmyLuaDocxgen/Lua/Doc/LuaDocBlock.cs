using System.Text;

namespace EmmyLuaDocxgen.Lua.Doc;

public sealed class LuaDocBlock
{
    private readonly List<LuaDocLine> _lines = [];

    public int Count => _lines.Count;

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

    public string Generate()
    {
        if (_lines.Count == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder(_lines.Count * 32);

        for (int i = 0; i < _lines.Count; i++)
        {
            if (i > 0)
            {
                builder.Append('\n');
            }

            builder.Append(_lines[i].Generate());
        }

        return builder.ToString();
    }
}
