using System.Text;
using EmmyLuaDocxgen.Model;
using Microsoft.Extensions.Logging;

namespace EmmyLuaDocxgen.Emit;

internal sealed class OutputWriter(ILogger<OutputWriter> logger)
{
    private const int MaxFileBytes = 400_000;

    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    public IReadOnlyList<string> Write(ModelBuildResult model, string outputDirectory)
    {
        string root = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(root);

        List<string> written = [];

        foreach (LuaFileModel file in model.Files)
        {
            written.AddRange(WriteFile(file, root));
        }

        written.Add(WriteText(Path.Combine(root, "global.lua"), SourceEmitter.EmitGlobal(model.Global)));

        return written;
    }

    private IEnumerable<string> WriteFile(LuaFileModel file, string root)
    {
        List<TypeModel> chunk = [];
        int chunkBytes = 0;
        int part = 1;

        foreach (TypeModel type in file.Types)
        {
            int typeBytes = EstimateBytes(type);

            if (chunk.Count > 0 && chunkBytes + typeBytes > MaxFileBytes)
            {
                yield return WriteChunk(file, root, part++, chunk);

                chunk = [];
                chunkBytes = 0;
            }

            chunk.Add(type);
            chunkBytes += typeBytes;
        }

        if (chunk.Count > 0)
        {
            yield return WriteChunk(file, root, part, chunk);
        }
    }

    private string WriteChunk(LuaFileModel file, string root, int part, List<TypeModel> types)
    {
        string baseName = file.Namespace.Length == 0
            ? "Root"
            : file.Namespace.Replace('.', Path.DirectorySeparatorChar);
        string relativePath = part == 1 ? $"{baseName}.lua" : $"{baseName}.part{part}.lua";

        return WriteText(
            Path.Combine(root, relativePath),
            SourceEmitter.EmitFile(file with { Types = types }));
    }

    private string WriteText(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, Utf8NoBom);
        logger.LogDebug("Generated: {OutputPath}", path);

        return path;
    }

    private static int EstimateBytes(TypeModel type) =>
        type.Name.Length * 4
        + type.Members.Count * 160
        + type.EnumMembers.Count * 40
        + 200;
}
