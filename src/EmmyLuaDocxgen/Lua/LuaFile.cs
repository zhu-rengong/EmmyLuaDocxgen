namespace EmmyLuaDocxgen.Lua;

public sealed record LuaFile
{
    public string AssemblyName { get; init; } = string.Empty;

    public LuaNamespace Namespace { get; init; } = default!;
}

public sealed record LuaGlobal
{
    public List<string> Namespaces { get; init; } = [];

    public List<LuaClassStub> ExternalTypes { get; init; } = [];
}
