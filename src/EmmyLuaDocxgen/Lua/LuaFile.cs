namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaFile
{
    public string AssemblyName { get; init; } = string.Empty;

    public required LuaNamespace Namespace { get; init; }
}

internal sealed record LuaGlobal
{
    public List<string> Namespaces { get; init; } = [];

    public List<LuaClassStub> ExternalTypes { get; init; } = [];
}
