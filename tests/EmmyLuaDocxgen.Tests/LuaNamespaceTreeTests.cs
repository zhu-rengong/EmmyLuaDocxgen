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

    [Fact]
    public void PrintsExternalClassStubsAfterNamespaceTree()
    {
        var global = new LuaGlobal
        {
            Namespaces = ["Example.Core"],
            ExternalTypes =
            [
                new LuaClassStub { Name = "System.DateTime" },
                new LuaClassStub
                {
                    Name = "System.Collections.Generic.List",
                    GenericParameters = ["T"]
                }
            ]
        };

        var expected = Lines(
            "---@meta",
            string.Empty,
            "CS = {",
            "    Example = {",
            "        Core = {}",
            "    }",
            "}",
            string.Empty,
            "---@class System.DateTime",
            string.Empty,
            "---@class System.Collections.Generic.List<T>");

        Assert.Equal(expected, _printer.PrintGlobal(global));
    }

    private static string Lines(params string[] lines) => string.Join('\n', lines) + "\n";
}
