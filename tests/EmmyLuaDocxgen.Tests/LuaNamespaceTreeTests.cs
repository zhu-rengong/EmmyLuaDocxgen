using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaNamespaceTreeTests
{
    [Fact]
    public void BuildsSortedNestedTable()
    {
        LuaNamespaceTree.ConstructNamespaceTree(["Example.Core", "Example.Battle"], out string luaTable);

        var expected = string.Join(
            Environment.NewLine,
            "CS = {",
            "    Example = {",
            "        Battle = {},",
            "        Core = {}",
            "    }",
            "}") + Environment.NewLine;

        Assert.Equal(expected, luaTable);
    }

    [Fact]
    public void IgnoresEmptyNamespaces()
    {
        LuaNamespaceTree.ConstructNamespaceTree([string.Empty], out string luaTable);

        var expected = "CS = {}" + Environment.NewLine;

        Assert.Equal(expected, luaTable);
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
