namespace EmmyLuaDocxgen.Configuration;

internal sealed class GeneratorOptions
{
    public List<AssemblyOptions> Assemblies { get; set; } = [];

    public string OutputDir { get; set; } = "output";
}

internal sealed class AssemblyOptions
{
    public string Path { get; set; } = string.Empty;

    public bool IncludeNonPublic { get; set; } = true;

    public List<string> Types { get; set; } = [];
}
