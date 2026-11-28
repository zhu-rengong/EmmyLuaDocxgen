using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Lua;

public sealed record LuaFile : LuaNode
{
    public string AssemblyName { get; init; } = string.Empty;

    public LuaNamespace Namespace { get; init; } = default!;

    public override string Generate()
    {
        var header = new LuaDocBlock()
            .Add(LuaDocTag.Meta())
            .Add(new LuaDocText($"Auto-generated from {AssemblyName}"))
            .Add(new LuaDocText($"Namespace: {(string.IsNullOrEmpty(Namespace.Name) ? "-" : Namespace.Name)}"));

        return $"{header.Generate()}\n\n{Namespace.Generate()}\n";
    }
}

public sealed record LuaGlobal : LuaNode
{
    public List<string> Namespaces { get; init; } = [];

    public override string Generate()
    {
        LuaNamespaceTree.ConstructNamespaceTree(Namespaces, out string luaTable);

        return new LuaDocBlock().Add(LuaDocTag.Meta()).Generate() + $"\n\n{luaTable}\n";
    }
}
