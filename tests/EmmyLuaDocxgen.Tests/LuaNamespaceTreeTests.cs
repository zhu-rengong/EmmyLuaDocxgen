using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaNamespaceTreeTests
{
    private readonly LuaSourcePrinter _printer = new();

    [Fact]
    public void BuildsSortedNestedTable()
    {
        var tree = LuaNamespaceTree.Construct(["Example.Core", "Example.Battle"]);

        Assert.Equal("CS", tree.Name);
        Assert.True(tree.Children.ContainsKey("Example"));
        Assert.Equal(2, tree.Children["Example"].Children.Count);
    }

    [Fact]
    public void IgnoresEmptyNamespaces()
    {
        Assert.Empty(LuaNamespaceTree.Construct([string.Empty]).Children);
    }

    [Fact]
    public void PrintsNestedTableWithOrdinalOrder()
    {
        var expected = Lines(
            "---@meta",
            string.Empty,
            "CS = {",
            "    Example = {",
            "        Battle = {},",
            "        Core = {}",
            "    }",
            "}");

        var global = new LuaGlobal { Namespaces = ["Example.Core", "Example.Battle"] };

        Assert.Equal(expected, _printer.PrintGlobal(global));
    }

    [Fact]
    public void PrintsEmptyRootWhenNoNamespaceIsRegistered()
    {
        var expected = Lines("---@meta", string.Empty, "CS = {}");

        Assert.Equal(expected, _printer.PrintGlobal(new LuaGlobal()));
    }

    private static string Lines(params string[] lines) => string.Join('\n', lines) + "\n";
}
