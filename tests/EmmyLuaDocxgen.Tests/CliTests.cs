using System.CommandLine;
using EmmyLuaDocxgen.Cli;

namespace EmmyLuaDocxgen.Tests;

public sealed class CliTests
{
    [Fact]
    public void RootCommandExposesExpectedOptions()
    {
        RootCommand command = RootCommandFactory.Create();

        Assert.Contains(command.Options, option => option.Name == "--config");
        Assert.Contains(command.Options, option => option.Name == "--profile");
        Assert.Contains(command.Options, option => option.Name == "--output");
        Assert.Contains(command.Options, option => option.Name == "--verbose");
    }

    [Fact]
    public void RootCommandRequiresConfigurationFile()
    {
        RootCommand command = RootCommandFactory.Create();
        int exitCode = command.Parse([]).Invoke();

        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void RejectsBothPositionalAndOptionConfiguration()
    {
        RootCommand command = RootCommandFactory.Create();
        int exitCode = command.Parse(["config.jsonc", "--config", "other.jsonc"]).Invoke();

        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void ReportsMissingConfigurationFile()
    {
        RootCommand command = RootCommandFactory.Create();
        int exitCode = command.Parse(["missing-config.jsonc"]).Invoke();

        Assert.Equal(1, exitCode);
    }
}
