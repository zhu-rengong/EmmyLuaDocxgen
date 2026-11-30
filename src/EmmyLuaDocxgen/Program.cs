using EmmyLuaDocxgen.Cli;

namespace EmmyLuaDocxgen;

public static class Program
{
    public static int Main(string[] args) => RootCommandFactory.Create().Parse(args).Invoke();
}
