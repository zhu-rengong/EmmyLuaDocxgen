using System.Text;
using EmmyLuaDocxgen.Emit;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class EmitTests
{
    [Fact]
    public void EmitsLfOnly()
    {
        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [CreateClass()], ["Example"]));

        Assert.DoesNotContain('\r', output);
    }

    [Fact]
    public void ClassDeclarationIsAdjacentToAssignment()
    {
        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [CreateClass()], ["Example"]));
        string[] lines = output.Split('\n');
        int classIndex = Array.FindIndex(lines, line => line.StartsWith("---@class", StringComparison.Ordinal));
        int assignmentIndex = Array.FindIndex(lines, line => line == "CS.Ns.Sample = {}");

        Assert.True(classIndex >= 0);
        Assert.Equal(classIndex + 1, assignmentIndex);
    }

    [Fact]
    public void KeywordMemberNameIsQuoted()
    {
        TypeModel type = CreateClass(new MethodModel(
            "end",
            false,
            MemberAccess.Public,
            [],
            [],
            [],
            [],
            false,
            false,
            null,
            null));

        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [type], ["Example"]));

        Assert.Contains("CS.Ns.Sample[\"end\"] = function(", output, StringComparison.Ordinal);
    }

    [Fact]
    public void PrivateMemberCarriesVisibility()
    {
        TypeModel type = CreateClass(members:
        [
            new FieldModel("Secret", LuaTypeRef.Integer, MemberAccess.Private, null)
        ]);

        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [type], ["Example"]));

        Assert.Contains("---@field private Secret integer", output, StringComparison.Ordinal);
    }

    [Fact]
    public void EventIsEmittedAsFacadeField()
    {
        TypeModel type = CreateClass(members:
        [
            new EventModel("Changed", MemberAccess.Public, new NamedTypeRef("fun()"), null)
        ]);

        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [type], ["Example"]));

        Assert.Contains("---@field Changed CS.EventFacade<fun()>", output, StringComparison.Ordinal);
    }

    [Fact]
    public void GlobalDeclaresEventFacade()
    {
        string output = SourceEmitter.EmitGlobal(new LuaGlobalModel([], []));

        Assert.Contains("---@class CS.EventFacade<THandler>", output, StringComparison.Ordinal);
        Assert.Contains("CS.EventFacade = {}", output, StringComparison.Ordinal);
    }

    [Fact]
    public void ReturnSlotsAreEmittedInOrder()
    {
        TypeModel type = CreateClass(members:
        [
            new MethodModel(
                "TryGet",
                false,
                MemberAccess.Public,
                [],
                [new ParameterModel("key", LuaTypeRef.String, false, false)],
                [
                    new ReturnModel(null, LuaTypeRef.Boolean),
                    new ReturnModel("value", LuaTypeRef.Integer)
                ],
                [],
                false,
                false,
                null,
                null)
        ]);

        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [type], ["Example"]));

        Assert.Contains("---@return boolean\n---@return integer\n", output, StringComparison.Ordinal);
    }

    [Fact]
    public void GenericClassKeepsParameterNames()
    {
        TypeModel type = CreateClass() with { GenericParameters = ["TKey", "TValue"] };

        string output = SourceEmitter.EmitFile(new LuaFileModel("Ns", [type], ["Example"]));

        Assert.Contains("---@class CS.Ns.Sample<TKey, TValue>", output, StringComparison.Ordinal);
    }

    [Fact]
    public void Utf8WithoutBomIsWritten()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"EmmyLuaDocxgen.Emit.{Guid.NewGuid():N}");

        try
        {
            var writer = new OutputWriter(Microsoft.Extensions.Logging.Abstractions.NullLogger<OutputWriter>.Instance);
            writer.Write(
                new ModelBuildResult([new LuaFileModel("Ns", [CreateClass()], ["Example"])], new LuaGlobalModel([], [])),
                directory);

            byte[] bytes = File.ReadAllBytes(Path.Combine(directory, "Ns.lua"));

            Assert.False(bytes is [0xEF, 0xBB, 0xBF, ..]);
            Assert.Equal(bytes, new UTF8Encoding(false).GetBytes(Encoding.UTF8.GetString(bytes)));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    private static TypeModel CreateClass(MethodModel? method = null, params MemberModel[] members)
    {
        List<MemberModel> all = [.. members];

        if (method is not null)
        {
            all.Add(method);
        }

        return new TypeModel
        {
            Name = "CS.Ns.Sample",
            Namespace = "Ns",
            Kind = TypeModelKind.Class,
            Members = all
        };
    }
}
