namespace EmmyLuaDocxgen.Configuration;

public sealed record GeneratorOptions
{
    public required List<AssemblyOptions> Assemblies { get; init; } = [];

    public string OutputDir { get; init; } = "output";
}

public sealed record AssemblyOptions
{
    public required string Path { get; init; } = string.Empty;

    public required List<string> Types { get; init; } = [];
}
