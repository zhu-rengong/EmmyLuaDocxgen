using System.ComponentModel.DataAnnotations;

namespace EmmyLuaDocxgen.Configuration;

internal sealed class GeneratorOptions
{
    [Required]
    [MinLength(1)]
    public List<AssemblyOptions> Assemblies { get; set; } = [];

    [Required]
    public string OutputDir { get; set; } = "output";
}

internal sealed class AssemblyOptions
{
    [Required]
    public string Path { get; set; } = string.Empty;

    public bool IncludeNonPublic { get; set; } = true;

    [Required]
    [MinLength(1)]
    public List<string> Types { get; set; } = [];
}
