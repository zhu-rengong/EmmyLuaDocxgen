namespace EmmyLuaDocxgen.Model;

internal sealed record ModelBuildResult(IReadOnlyList<LuaFileModel> Files, LuaGlobalModel Global);
