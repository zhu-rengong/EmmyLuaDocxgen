using EmmyLuaDocxgen.AssemblyLoading;

namespace EmmyLuaDocxgen.Tests;

public sealed class WildcardFilterTests
{
    [Theory]
    [InlineData("Example.Core.Entity", "Example.Core.*", true)]
    [InlineData("Example.Core.Entity", "Example.*", true)]
    [InlineData("Example.Core.Entity", "*", true)]
    [InlineData("Example.Core.Entity", "Example.Core.Entity", true)]
    [InlineData("Example.Core.Entity", "Example.Battle.*", false)]
    [InlineData("Example.Core.Entity", "*Entity", true)]
    [InlineData("Example.Core.Entity", "Example.*.Entity", true)]
    [InlineData("Example.Core.Entity", "Example.*Entity", true)]
    [InlineData("Foo", "F*o", true)]
    [InlineData("Foo", "F?o", false)]
    [InlineData("Foo", "", false)]
    [InlineData("", "", true)]
    [InlineData("", "*", true)]
    [InlineData("FooBarBaz", "Foo*Baz", true)]
    [InlineData("FooBarBaz", "*Bar*", true)]
    [InlineData("FooBarBaz", "Baz*", false)]
    [InlineData("Foo", "**", true)]
    [InlineData("Foo", "F**o", true)]
    [InlineData("Foo", "*F*o*", true)]
    [InlineData("Foo", "*o*F", false)]
    [InlineData("Foo", "FooBar", false)]
    [InlineData("FooBar", "Foo", false)]
    public void MatchesWildcardPatterns(string value, string pattern, bool expected)
    {
        Assert.Equal(expected, WildcardFilter.Matches(value, pattern));
    }
}
