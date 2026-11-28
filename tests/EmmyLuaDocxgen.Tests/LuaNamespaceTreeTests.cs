using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaNamespaceTreeTests
{
    [Fact]
    public void BuildsSortedNestedTable()
    {
        LuaNamespaceTree.ConstructNamespaceTree(["Example.Core", "Example.Battle"], out string luaTable);

        var expected = string.Join(
            '\n',
            "CS = {",
            "    Example = {",
            "        Battle = {},",
            "        Core = {}",
            "    }",
            "}");

        Assert.Equal(expected, luaTable);
    }

    [Fact]
    public void IgnoresEmptyNamespaces()
    {
        LuaNamespaceTree.ConstructNamespaceTree([string.Empty], out string luaTable);

        Assert.Equal("CS = {}", luaTable);
    }

    [Fact]
    public void SortsSiblingNamespaces()
    {
        LuaNamespaceTree.ConstructNamespaceTree(["Zeta", "Alpha"], out string luaTable);

        Assert.Contains("Alpha = {}", luaTable);
        Assert.Contains("Zeta = {}", luaTable);
        Assert.True(
            luaTable.IndexOf("Alpha", StringComparison.Ordinal) < luaTable.IndexOf("Zeta", StringComparison.Ordinal));
    }
}
