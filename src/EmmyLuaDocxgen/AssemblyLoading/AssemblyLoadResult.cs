using System.Reflection;

namespace EmmyLuaDocxgen.AssemblyLoading;

internal abstract record AssemblyLoadResult
{
    public static readonly AssemblyLoadResult NotFound = new NotFoundResult();

    public static readonly AssemblyLoadResult Failed = new FailedResult();

    public sealed record Success(Assembly Assembly, List<Type> Types, string AssemblyName) : AssemblyLoadResult;

    private sealed record NotFoundResult : AssemblyLoadResult;

    private sealed record FailedResult : AssemblyLoadResult;
}
