using EmmyLuaDocxgen.Extensions;

namespace EmmyLuaDocxgen.Tests;

public sealed class StringExtensionsTests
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
    [InlineData(null, null, true)]
    [InlineData(null, "*", false)]
    [InlineData("Foo", null, false)]
    public void MatchesWildcard(string? value, string? pattern, bool expected)
    {
        Assert.Equal(expected, value.MatchesWildcard(pattern));
    }

    [Fact]
    public void TabPrependsSpaces()
    {
        Assert.Equal("    value", "value".Tab(4));
        Assert.Equal("value", "value".Tab(0));
    }
}
