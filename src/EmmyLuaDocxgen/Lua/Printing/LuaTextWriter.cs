using System.Text;

namespace EmmyLuaDocxgen.Lua.Printing;

internal sealed class LuaTextWriter
{
    private const int IndentSize = 4;

    private readonly StringBuilder _builder = new();

    private bool _endsWithBlankLine;

    public int Indent { get; set; }

    public void WriteLine(string line)
    {
        _builder.Append(' ', Indent * IndentSize);
        _builder.Append(line);
        _builder.Append('\n');
        _endsWithBlankLine = false;
    }

    public void WriteBlankLine()
    {
        if (_builder.Length == 0 || _endsWithBlankLine)
        {
            return;
        }

        _builder.Append('\n');
        _endsWithBlankLine = true;
    }

    public string ToSource() => _builder.ToString();
}
