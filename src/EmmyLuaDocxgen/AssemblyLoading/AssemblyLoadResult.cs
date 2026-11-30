using System.Reflection;

namespace EmmyLuaDocxgen.AssemblyLoading;

internal sealed record AssemblyLoadResult(
    MetadataLoadContext Context,
    string AssemblyName,
    List<Type> Types) : IDisposable
{
    public void Dispose() => Context.Dispose();
}
