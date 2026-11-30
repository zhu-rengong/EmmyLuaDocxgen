using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class EmitTests
{
    [Fact]
    public void EmitsLfOnly()
    {
        string output = SourceEmitter.EmitFile(new LuaFileModel("Example", "Ns", [CreateClass()]));

        Assert.DoesNotContain('\r', output);
    }

    [Fact]
    public void HeaderHasNoBlankLine()
    {
        string[] lines = SourceEmitter
            .EmitFile(new LuaFileModel("Example", "Ns", [CreateClass()]))
            .Split('\n');

        Assert.Equal("---@meta", lines[0]);
        Assert.Equal("--- Auto-generated from Example", lines[1]);
        Assert.Equal("--- Namespace: Ns", lines[2]);
    }

    [Fact]
    public void RootNamespaceUsesDash()
    {
        string[] lines = SourceEmitter
            .EmitFile(new LuaFileModel("Example", string.Empty, [CreateClass()]))
            .Split('\n');

        Assert.Equal("--- Namespace: -", lines[2]);
    }

    [Fact]
    public void ClassAnnotationHasNoValuePrefix()
    {
        string output = SourceEmitter.EmitFile(new LuaFileModel("Example", "Ns", [CreateClass()]));

        Assert.Contains("---@class Ns.Sample", output, StringComparison.Ordinal);
        Assert.Contains("CS.Ns.Sample = {}", output, StringComparison.Ordinal);
        Assert.DoesNotContain("---@class CS.", output, StringComparison.Ordinal);
    }

    [Fact]
    public void ClassDeclarationIsAdjacentToAssignment()
    {
        string[] lines = SourceEmitter
            .EmitFile(new LuaFileModel("Example", "Ns", [CreateClass()]))
            .Split('\n');
        int classIndex = Array.FindIndex(lines, line => line.StartsWith("---@class", StringComparison.Ordinal));
        int assignmentIndex = Array.FindIndex(lines, line => line == "CS.Ns.Sample = {}");

        Assert.True(classIndex >= 0);
        Assert.Equal(classIndex + 1, assignmentIndex);
    }

    [Fact]
    public void PlaceholderHasNoAssignment()
    {
        TypeModel placeholder = new()
        {
            Name = "System.Version",
            Namespace = "System",
            Kind = TypeModelKind.Class,
            IsPlaceholder = true
        };

        string output = SourceEmitter.EmitGlobal(new LuaGlobalModel([], [placeholder]));

        Assert.Contains("---@class System.Version", output, StringComparison.Ordinal);
        Assert.DoesNotContain("System.Version = {}", output, StringComparison.Ordinal);
        Assert.DoesNotContain("EventFacade", output, StringComparison.Ordinal);
    }

    [Fact]
    public void OutParameterBecomesReturnSlot()
    {
        MethodModel method = new(
            "Divide",
            false,
            MemberAccess.Public,
            [],
            [new ParameterModel("value", new NamedTypeRef("System.Int32"), false, false)],
            [
                new ReturnModel(null, LuaTypeRef.Nil),
                new ReturnModel("quotient", new NamedTypeRef("System.Int32")),
                new ReturnModel("remainder", new NamedTypeRef("System.Int32"))
            ],
            [],
            false,
            false,
            false);

        string output = SourceEmitter.EmitFile(new LuaFileModel("Example", "Ns", [CreateClass([method])]));

        Assert.Contains("---@return nil\n", output, StringComparison.Ordinal);
        Assert.Contains("---@return System.Int32 # quotient\n", output, StringComparison.Ordinal);
        Assert.Contains("---@return System.Int32 # remainder\n", output, StringComparison.Ordinal);
    }

    private static TypeModel CreateClass(params MemberModel[] members) => new()
    {
        Name = "Ns.Sample",
        Namespace = "Ns",
        Kind = TypeModelKind.Class,
        Members = [.. members]
    };
}
