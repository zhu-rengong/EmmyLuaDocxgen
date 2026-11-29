namespace EmmyLuaDocxgen.Tests;

internal static class TestPaths
{
    public static string ExampleAssembly { get; } = Path.Combine(AppContext.BaseDirectory, "fixtures", "Example.dll");

    public static string SecondExampleAssembly { get; } = Path.Combine(AppContext.BaseDirectory, "fixtures", "Example.Second.dll");

    public static string Snapshots { get; } = Path.Combine(AppContext.BaseDirectory, "Snapshots");
}
