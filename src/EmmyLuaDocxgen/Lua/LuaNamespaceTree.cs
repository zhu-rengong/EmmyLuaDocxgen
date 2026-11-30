namespace EmmyLuaDocxgen.Lua;

internal sealed class LuaNamespaceTree
{
    private LuaNamespaceTree(string name)
    {
        Name = name;
        Children = new SortedDictionary<string, LuaNamespaceTree>(StringComparer.Ordinal);
    }

    public string Name { get; }

    public SortedDictionary<string, LuaNamespaceTree> Children { get; }

    public static LuaNamespaceTree Construct(IEnumerable<string> namespaces)
    {
        var root = new LuaNamespaceTree("CS");

        foreach (var namespaceName in namespaces)
        {
            if (string.IsNullOrEmpty(namespaceName))
            {
                continue;
            }

            var tree = root;

            foreach (string part in namespaceName.Split('.'))
            {
                tree = tree.GetOrCreateChild(part);
            }
        }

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
}
