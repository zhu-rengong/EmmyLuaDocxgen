using System.Diagnostics;
using System.Text.Json;

namespace EmmyLuaDocxgen.Tests;

internal sealed record LuaLsDiagnostic(string Uri, string Code, string Message, int Line);

internal sealed class LuaLsRunner(string executablePath)
{
    private static readonly string[] AnnotationDiagnosticPrefixes = ["LUADOC_", "LUA_DOC_"];
    private static readonly string[] AnnotationDiagnosticCodes =
    [
        "undefined-doc-class",
        "undefined-doc-name",
        "undefined-doc-param",
        "circle-doc-class",
        "doc-field-no-class",
        "unknown-operator",
        "incomplete-signature-doc",
        "duplicate-doc-alias",
        "duplicate-doc-field",
        "duplicate-doc-param",
        "missing-local-export-doc"
    ];

    public string ExecutablePath { get; } = executablePath;

    public static string? Locate()
    {
        string? configured = Environment.GetEnvironmentVariable("LUALS_BIN");

        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
        {
            return configured;
        }

        foreach (string candidate in EnumerateCandidates())
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    public IReadOnlyList<LuaLsDiagnostic> Check(string root, string workingDirectory)
    {
        string resultPath = Path.Combine(workingDirectory, "check.json");
        var arguments = new List<string>
        {
            $"--check={root}",
            "--check_format=json",
            $"--check_out_path={resultPath}",
            "--logpath=" + Path.Combine(workingDirectory, "logs")
        };

        Run(arguments, workingDirectory);

        if (!File.Exists(resultPath))
        {
            throw new InvalidOperationException($"lua-language-server did not write a report to {resultPath}.");
        }

        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(resultPath));
        List<LuaLsDiagnostic> diagnostics = [];

        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            return diagnostics;
        }

        foreach (JsonProperty file in document.RootElement.EnumerateObject())
        {
            if (file.Value.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (JsonElement diagnostic in file.Value.EnumerateArray())
            {
                diagnostics.Add(new LuaLsDiagnostic(
                    file.Name,
                    diagnostic.GetProperty("code").GetString() ?? string.Empty,
                    diagnostic.GetProperty("message").GetString() ?? string.Empty,
                    diagnostic.GetProperty("range").GetProperty("start").GetProperty("line").GetInt32()));
            }
        }

        return diagnostics;
    }

    public void ExportDocs(string root, string outputDirectory, string workingDirectory)
    {
        var arguments = new List<string>
        {
            $"--doc={root}",
            $"--doc_out_path={outputDirectory}",
            "--logpath=" + Path.Combine(workingDirectory, "logs")
        };

        Run(arguments, workingDirectory);
    }

    public static bool IsAnnotationDiagnostic(LuaLsDiagnostic diagnostic) =>
        AnnotationDiagnosticPrefixes.Any(prefix => diagnostic.Code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        || AnnotationDiagnosticCodes.Contains(diagnostic.Code, StringComparer.OrdinalIgnoreCase);

    private void Run(IReadOnlyList<string> arguments, string workingDirectory)
    {
        Directory.CreateDirectory(workingDirectory);

        ProcessStartInfo startInfo = new(ExecutablePath)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Failed to start {ExecutablePath}.");

        string stdout = process.StandardOutput.ReadToEnd();
        string stderr = process.StandardError.ReadToEnd();

        if (!process.WaitForExit(TimeSpan.FromMinutes(5)))
        {
            process.Kill(entireProcessTree: true);

            throw new TimeoutException($"lua-language-server timed out: {string.Join(' ', arguments)}");
        }

        if (process.ExitCode != 0 && process.ExitCode != 1)
        {
            throw new InvalidOperationException(
                $"lua-language-server exited with {process.ExitCode}: {stdout}{stderr}");
        }
    }

    private static IEnumerable<string> EnumerateCandidates()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] roots =
        [
            Path.Combine(userProfile, ".vscode", "extensions"),
            Path.Combine(userProfile, ".vscode-insiders", "extensions"),
            Path.Combine(appData, "Code", "User", "globalStorage"),
            Path.Combine(userProfile, "scoop", "apps"),
            Path.Combine(userProfile, ".local", "share", "nvim", "mason", "bin")
        ];

        foreach (string root in roots)
        {
            if (!Directory.Exists(root))
            {
                continue;
            }

            foreach (string candidate in EnumerateUnder(root))
            {
                yield return candidate;
            }
        }
    }

    private static IEnumerable<string> EnumerateUnder(string root)
    {
        IEnumerable<string> files;

        try
        {
            files = Directory.EnumerateFiles(root, "lua-language-server*", SearchOption.AllDirectories);
        }
        catch (IOException)
        {
            yield break;
        }
        catch (UnauthorizedAccessException)
        {
            yield break;
        }

        foreach (string file in files)
        {
            string name = Path.GetFileName(file);

            if (name is "lua-language-server.exe" or "lua-language-server")
            {
                yield return file;
            }
        }
    }
}
