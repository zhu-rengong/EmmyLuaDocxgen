using System.Text;
using EmmyLuaDocxgen.Model;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Emit;

internal sealed class OutputWriter(ILogger<OutputWriter> logger)
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    public IReadOnlyList<string> Write(ModelBuildResult model, string outputDirectory)
    {
        string root = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(root);

        List<string> written = [];

        foreach (LuaFileModel file in model.Files)
        {
            string relativePath = file.Namespace.Length == 0
                ? "-"
                : file.Namespace.Replace('.', Path.DirectorySeparatorChar);

            written.Add(WriteFile(
                Path.Combine(root, file.AssemblyName, $"{relativePath}.lua"),
                SourceEmitter.EmitFile(file)));
        }

        written.Add(WriteFile(Path.Combine(root, "global.lua"), SourceEmitter.EmitGlobal(model.Global)));

        return written;
    }

    private string WriteFile(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, Utf8NoBom);
        logger.LogDebug("Generated: {OutputPath}", path);

        return path;
    }
}
