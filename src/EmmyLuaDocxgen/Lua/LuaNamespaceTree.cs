using System.Text;
using EmmyLuaDocxgen.Extensions;

namespace EmmyLuaDocxgen.Lua;

public sealed class LuaNamespaceTree
{
    private LuaNamespaceTree(string name)
    {
        Name = name;
        Children = [];
    }

    public string Name { get; }

    public SortedDictionary<string, LuaNamespaceTree> Children { get; }

    public static LuaNamespaceTree ConstructNamespaceTree(List<string> namespaces, out string luaTable)
    {
        var root = new LuaNamespaceTree("CS");

        foreach (var namespaceName in namespaces)
        {
            if (string.IsNullOrEmpty(namespaceName))
            {
                continue;
            }

            var tree = root;
            string[] namespaceSequence = namespaceName.Split('.');

            foreach (string part in namespaceSequence)
            {
                tree = tree.GetOrCreateChild(part);
            }
        }

        luaTable = GenerateLuaTable(root, trail: true, deep: 0);

        return root;
    }

    private LuaNamespaceTree GetOrCreateChild(string name)
    {
        if (!Children.TryGetValue(name, out var child))
        {
            child = new LuaNamespaceTree(name);
            Children[name] = child;
        }

        return child;
    }

    private static string GenerateLuaTable(LuaNamespaceTree tree, bool trail, int deep)
    {
        StringBuilder lines = new();
        int indent = deep * 4;

        lines.Append($"{tree.Name} = {{".Tab(indent));

        if (tree.Children.Count > 0)
        {
            lines.AppendLine();
            int count = 0;
            foreach (var child in tree.Children.Values)
            {
                lines.Append(GenerateLuaTable(child, trail: ++count == tree.Children.Count, deep + 1));
            }
        }

        lines.AppendLine($"}}{(trail ? string.Empty : ",")}".Tab(tree.Children.Count > 0 ? indent : 0));

        return lines.ToString();
    }
}
