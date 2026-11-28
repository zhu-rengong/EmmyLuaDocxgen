using EmmyLuaDocxgen.Cli;

namespace EmmyLuaDocxgen;

public static class Program
{
    public static Task<int> Main(string[] args) => RootCommandFactory.Create().Parse(args).InvokeAsync();
}
