using System.Runtime.CompilerServices;

namespace EmmyLuaDocxgen.Extensions;

internal static class StringExtensions
{
    public static string Tab(this string value, int count) => $"{new string(' ', count)}{value}";

    public static bool MatchesWildcard(this string? value, string? pattern)
    {
        if (pattern is null)
        {
            return value is null;
        }

        if (value is null)
        {
            return false;
        }

        return MatchWildcard(value.AsSpan(), pattern.AsSpan());
    }

    private static bool MatchWildcard(ReadOnlySpan<char> value, ReadOnlySpan<char> pattern)
    {
        if (pattern.IsEmpty)
        {
            return value.IsEmpty;
        }

        var tokenCount = ParsePattern(pattern, out var prefixWildcard, out var suffixWildcard);

        return (tokenCount, prefixWildcard, suffixWildcard) switch
        {
            (0, _, _) => true,
            (1, false, false) => value.SequenceEqual(pattern),
            _ => MatchTokens(value, pattern, tokenCount, prefixWildcard, suffixWildcard)
        };
    }

    private static bool MatchTokens(ReadOnlySpan<char> value, ReadOnlySpan<char> pattern,
        int tokenCount, bool prefixWildcard, bool suffixWildcard)
    {
        Span<Range> stackTokens = stackalloc Range[tokenCount];
        ExtractTokens(pattern, stackTokens, tokenCount);
        return MatchTokens(value, pattern, stackTokens, tokenCount, prefixWildcard, suffixWildcard);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ParsePattern(ReadOnlySpan<char> pattern,
        out bool prefixWildcard, out bool suffixWildcard)
    {
        prefixWildcard = pattern[0] == '*';
        suffixWildcard = pattern[^1] == '*';

        var count = 0;
        var inToken = false;

        foreach (var character in pattern)
        {
            if (character != '*' && !inToken)
            {
                count++;
                inToken = true;
            }
            else if (character == '*')
            {
                inToken = false;
            }
        }

        return count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ExtractTokens(ReadOnlySpan<char> pattern, Span<Range> tokens, int expectedCount)
    {
        var index = 0;
        var start = 0;

        for (var i = 0; i < pattern.Length && index < expectedCount; i++)
        {
            if (pattern[i] == '*')
            {
                if (i > start)
                {
                    tokens[index++] = new Range(start, i);
                }

                start = i + 1;
            }
        }

        if (start < pattern.Length && index < expectedCount)
        {
            tokens[index++] = new Range(start, pattern.Length);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool MatchTokens(ReadOnlySpan<char> value, ReadOnlySpan<char> pattern,
        ReadOnlySpan<Range> tokens, int tokenCount, bool prefixWildcard, bool suffixWildcard)
    {
        var position = 0;
        var tokenIndex = 0;

        if (!prefixWildcard && tokenCount > 0)
        {
            var tokenSpan = pattern[tokens[tokenIndex++]];
            if (value.Length < tokenSpan.Length || !value.StartsWith(tokenSpan))
            {
                return false;
            }

            position = tokenSpan.Length;
        }

        if (!suffixWildcard && tokenCount > 0)
        {
            var tokenSpan = pattern[tokens[tokenCount - 1]];
            var start = value.Length - tokenSpan.Length;

            if (start < position || !value.Slice(start).SequenceEqual(tokenSpan))
            {
                return false;
            }

            return true;
        }

        var endIndex = suffixWildcard ? tokenCount : tokenCount - 1;
        for (var i = tokenIndex; i < endIndex; i++)
        {
            var tokenSpan = pattern[tokens[i]];
            var matchPosition = value.Slice(position).IndexOf(tokenSpan);

            if (matchPosition == -1)
            {
                return false;
            }

            position += matchPosition + tokenSpan.Length;
        }

        return true;
    }
}
