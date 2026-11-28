using EmmyLuaDocxgen.Logging;

namespace EmmyLuaDocxgen.Tests;

internal sealed class TestLogger : ILogger
{
    public List<string> Infos { get; } = [];

    public List<string> Warnings { get; } = [];

    public List<string> Errors { get; } = [];

    public void LogInfo(string message) => Infos.Add(message);

    public void LogWarning(string message) => Warnings.Add(message);

    public void LogError(string message) => Errors.Add(message);
}
