using System.Collections.Frozen;

namespace EmmyLuaDocxgen.Model;

internal static class LuaKeywords
{
    private static readonly FrozenSet<string> StatementKeywords = new[]
    {
        "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "goto", "if",
        "in", "local", "nil", "not", "or", "repeat", "return", "then", "true", "until", "while"
    }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> ReservedTypeNames = new[]
    {
        "any", "async", "boolean", "fun", "integer", "lightuserdata", "never", "number",
        "self", "string", "table", "thread", "unknown", "userdata", "CS"
    }.ToFrozenSet(StringComparer.Ordinal);

    public static bool IsStatementKeyword(string name) => StatementKeywords.Contains(name);

    public static bool IsReservedTypeName(string name) => ReservedTypeNames.Contains(name);

    public static string EscapeIfKeyword(string name) => IsStatementKeyword(name) ? $"__{name}__" : name;
}
