using System.Reflection;
using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class InteropProbeTests
{
    [Fact]
    public void GeneratedMembersExistInRuntimeDescriptor()
    {
        string? moonSharp = TestPaths.FindMoonSharp(out string? searched);

        Assert.SkipWhen(moonSharp is null, $"MoonSharp.Interpreter.dll not found; searched: {searched}");

        string assemblyPath = TestPaths.ExampleAssembly;
        using RuntimeDescriptorProbe? probe = RuntimeDescriptorProbe.TryCreate(moonSharp!, assemblyPath);

        Assert.NotNull(probe);

        IReadOnlyDictionary<string, ProbedType> probed = probe!.Probe(
            assemblyPath,
            type => type.Namespace?.StartsWith("Example.Interop", StringComparison.Ordinal) == true);

        Assert.NotEmpty(probed);

        Assembly fixture = Assembly.LoadFrom(assemblyPath);
        List<string> ghosts = [];

        foreach (var (fullName, runtime) in probed)
        {
            Assert.Null(runtime.Failure);

            Type fixtureType = fixture.GetType(fullName, throwOnError: true)!;
            HashSet<string> runtimeNames = new(runtime.Members.Select(member => member.Name), StringComparer.Ordinal);

            foreach (MemberModel member in Collect(fixtureType))
            {
                if (member is OperatorModel or IndexerModel || !IsPubliclyReachable(member))
                {
                    continue;
                }

                if (!runtimeNames.Contains(member.Name))
                {
                    ghosts.Add($"{fullName}.{member.Name}");
                }
            }
        }

        Assert.True(
            ghosts.Count == 0,
            $"Generated members missing from the runtime descriptor: {string.Join(", ", ghosts)}");
    }

    [Fact]
    public void RuntimeHidesMembersThatGeneratorAlsoHides()
    {
        string? moonSharp = TestPaths.FindMoonSharp(out string? searched);

        Assert.SkipWhen(moonSharp is null, $"MoonSharp.Interpreter.dll not found; searched: {searched}");

        string assemblyPath = TestPaths.ExampleAssembly;
        using RuntimeDescriptorProbe? probe = RuntimeDescriptorProbe.TryCreate(moonSharp!, assemblyPath);

        Assert.NotNull(probe);

        IReadOnlyDictionary<string, ProbedType> probed = probe!.Probe(
            assemblyPath,
            type => type.FullName == "Example.Interop.InteropSamples");

        ProbedType runtime = Assert.Single(probed.Values);
        HashSet<string> runtimeNames = new(runtime.Members.Select(member => member.Name), StringComparer.Ordinal);

        Assert.Contains("Changed", runtimeNames);
        Assert.DoesNotContain("Ticked", runtimeNames);
        Assert.DoesNotContain("Polled", runtimeNames);
    }

    private static bool IsPubliclyReachable(MemberModel member) => member switch
    {
        MethodModel method => method.Access == MemberAccess.Public,
        FieldModel field => field.Access == MemberAccess.Public,
        EventModel eventModel => eventModel.Access == MemberAccess.Public,
        _ => false
    };

    private static IReadOnlyList<MemberModel> Collect(Type type)
    {
        TypeRefCache cache = new();
        TypeRefResolver resolver = new(cache, new ReferencedTypeCollector());
        MemberCollector collector = new(resolver, new RestrictionSet([]), includeNonPublic: false);

        return collector.Collect(type);
    }
}
