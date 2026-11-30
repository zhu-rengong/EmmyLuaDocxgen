namespace EmmyLuaDocxgen.Tests;

internal static class TestPaths
{
    public static string ExampleAssembly { get; } = Path.Combine(AppContext.BaseDirectory, "fixtures", "Example.dll");

    public static string SecondExampleAssembly { get; } = Path.Combine(AppContext.BaseDirectory, "fixtures", "Example.Second.dll");

    public static string Snapshots { get; } = Path.Combine(AppContext.BaseDirectory, "Snapshots");

    public static string? FindMoonSharp(out string? searched)
    {
        string? configured = Environment.GetEnvironmentVariable("MOONSHARP_BIN");

        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
        {
            searched = configured;

            return configured;
        }

        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "MoonSharp.Interpreter.dll"),
            Path.Combine(AppContext.BaseDirectory, "fixtures", "MoonSharp.Interpreter.dll"),
            "G:/SteamLibrary/steamapps/common/Barotrauma/MoonSharp.Interpreter.dll",
            "G:/SteamLibrary/steamapps/workshop/content/602960/2559634234/Windows/Client/MoonSharp.Interpreter.dll"
        ];

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                searched = candidate;

                return candidate;
            }
        }

        searched = string.Join(", ", candidates);

        return null;
    }
}
