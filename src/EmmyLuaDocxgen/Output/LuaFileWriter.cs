using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Output;

internal sealed class LuaFileWriter
{
    private readonly ILogger<LuaFileWriter> _logger;
    private readonly LuaSourcePrinter _sourcePrinter;

    public LuaFileWriter(ILogger<LuaFileWriter> logger, LuaSourcePrinter sourcePrinter)
    {
        _logger = logger;
        _sourcePrinter = sourcePrinter;
    }

    public string Write(LuaFile luaFile, string outputDir)
    {
        string relativePath = string.IsNullOrEmpty(luaFile.Namespace.Name)
            ? "-"
            : luaFile.Namespace.Name.Replace('.', '/');
        string outputPath = Path.Combine(outputDir, luaFile.AssemblyName, $"{relativePath}.lua");

        WriteFile(outputPath, _sourcePrinter.PrintFile(luaFile));

        return outputPath;
    }

    public string WriteGlobal(LuaGlobal luaGlobal, string outputDir)
    {
        string outputPath = Path.Combine(outputDir, "global.lua");

        WriteFile(outputPath, _sourcePrinter.PrintGlobal(luaGlobal));

        return outputPath;
    }

    private void WriteFile(string outputPath, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        _logger.LogInformation("Generating: {OutputPath}", outputPath);

        File.WriteAllText(outputPath, content);
    }
}
