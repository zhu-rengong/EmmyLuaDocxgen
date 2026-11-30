using EmmyLuaDocxgen.Configuration;
using EmmyLuaDocxgen.Interop;

namespace EmmyLuaDocxgen.Tests;

public sealed class ConfigurationProfileTests : IDisposable
{
    private readonly List<string> _files = [];

    [Fact]
    public void ExtendsMergesParentAssembliesBeforeChild()
    {
        string path = WriteConfig(
            """
            {
              "sources": { "game": "C:/game" },
              "assemblyGroups": {
                "core": { "assemblies": [ { "path": "${game}/Core.dll", "types": ["*"] } ] }
              },
              "profiles": {
                "client": { "assemblyGroups": ["core"], "outputDir": "out/client" },
                "server": {
                  "extends": "client",
                  "outputDir": "out/server",
                  "assemblies": [ { "path": "${game}/Server.dll", "types": ["*"] } ]
                }
              }
            }
            """);

        GenerationPlan plan = ConfigurationLoader.Resolve(
            ConfigurationLoader.Load(path),
            "server",
            null);

        Assert.Equal("server", plan.ProfileName);
        Assert.Equal(2, plan.Assemblies.Count);
        Assert.EndsWith("out/server", plan.OutputDir.Replace('\\', '/'), StringComparison.Ordinal);
        Assert.Equal(["C:/game/Core.dll", "C:/game/Server.dll"], plan.Assemblies.Select(assembly => assembly.Path.Replace('\\', '/')));
    }

    [Fact]
    public void ChildOutputDirOverridesParent()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "parent": { "outputDir": "parent", "assemblies": [ { "path": "a.dll", "types": ["*"] } ] },
                "child": { "extends": "parent", "outputDir": "child" }
              }
            }
            """);

        GenerationPlan plan = ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "child", null);

        Assert.EndsWith("child", plan.OutputDir, StringComparison.Ordinal);
        Assert.Single(plan.Assemblies);
    }

    [Fact]
    public void UndefinedSourceFails()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "p": { "assemblies": [ { "path": "${missing}/a.dll", "types": ["*"] } ] }
              }
            }
            """);

        ConfigurationException exception = Assert.Throws<ConfigurationException>(() =>
            ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "p", null));

        Assert.Contains("missing", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void InheritanceCycleFails()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "a": { "extends": "b", "assemblies": [ { "path": "a.dll", "types": ["*"] } ] },
                "b": { "extends": "a", "assemblies": [ { "path": "b.dll", "types": ["*"] } ] }
              }
            }
            """);

        ConfigurationException exception = Assert.Throws<ConfigurationException>(() =>
            ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "a", null));

        Assert.Contains("cycle", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UndefinedAssemblyGroupFails()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "p": { "assemblyGroups": ["ghost"] }
              }
            }
            """);

        ConfigurationException exception = Assert.Throws<ConfigurationException>(() =>
            ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "p", null));

        Assert.Contains("ghost", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RemovedMembersAreRead()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "p": {
                  "assemblies": [ { "path": "a.dll", "types": ["*"] } ],
                  "removedMembers": [ { "type": "Ns.Type", "members": ["Secret"] } ]
                }
              }
            }
            """);

        GenerationPlan plan = ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "p", null);

        MemberRemovalOptions removal = Assert.Single(plan.Removals);
        Assert.Equal("Ns.Type", removal.Type);
        Assert.Equal(["Secret"], removal.Members);
    }

    [Fact]
    public void MultipleProfilesRequireSelection()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "a": { "assemblies": [ { "path": "a.dll", "types": ["*"] } ] },
                "b": { "assemblies": [ { "path": "b.dll", "types": ["*"] } ] }
              }
            }
            """);

        Assert.Throws<ConfigurationException>(() =>
            ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), null, null));
    }

    [Fact]
    public void OutputOverrideWins()
    {
        string path = WriteConfig(
            """
            {
              "profiles": {
                "p": { "outputDir": "configured", "assemblies": [ { "path": "a.dll", "types": ["*"] } ] }
              }
            }
            """);

        GenerationPlan plan = ConfigurationLoader.Resolve(ConfigurationLoader.Load(path), "p", "override");

        Assert.True(Path.IsPathRooted(plan.OutputDir));
        Assert.EndsWith("override", plan.OutputDir, StringComparison.Ordinal);
    }

    public void Dispose()
    {
        foreach (string file in _files)
        {
            File.Delete(file);
        }
    }

    private string WriteConfig(string content)
    {
        string path = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.{Guid.NewGuid():N}.jsonc");
        File.WriteAllText(path, content);
        _files.Add(path);

        return path;
    }
}
