using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class InteropContractTests
{
    [Fact]
    public void RefParameterKeepsInputAndAppendsReturnSlot()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Increment");

        ParameterModel parameter = Assert.Single(method.Parameters);
        Assert.Equal("value", parameter.Name);
        Assert.Equal(2, method.Returns.Count);
        Assert.Equal("nil", Assert.IsType<NamedTypeRef>(method.Returns[0].Type).Name);
        Assert.Null(method.Returns[0].Name);
        Assert.Equal("value", method.Returns[1].Name);
        Assert.Equal("System.Int32", Assert.IsType<NamedTypeRef>(method.Returns[1].Type).Name);
    }

    [Fact]
    public void MixedRefAndOutFollowsValueThenParameterOrder()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Calculate");

        Assert.Equal(["x", "y"], method.Parameters.Select(parameter => parameter.Name));
        Assert.Equal(3, method.Returns.Count);
        Assert.Equal("System.Int32", Assert.IsType<NamedTypeRef>(method.Returns[0].Type).Name);
        Assert.Null(method.Returns[0].Name);
        Assert.Equal("y", method.Returns[1].Name);
        Assert.Equal("message", method.Returns[2].Name);
    }

    [Fact]
    public void OutParameterProducesReturnSlotOnly()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "TryGet");

        ParameterModel parameter = Assert.Single(method.Parameters);
        Assert.Equal("key", parameter.Name);
        Assert.Equal(2, method.Returns.Count);
        Assert.Equal("value", method.Returns[1].Name);
    }

    [Fact]
    public void VoidMethodWithOutParameterReturnsNilFirst()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Split");

        Assert.Equal("nil", Assert.IsType<NamedTypeRef>(method.Returns[0].Type).Name);
        Assert.Equal(3, method.Returns.Count);
    }

    [Fact]
    public void MethodWithoutByRefProducesSingleReturn()
    {
        Assert.Single(GetMethod(typeof(RefOutSamples), "Plain").Returns);
    }

    [Fact]
    public void VoidMethodWithoutByRefProducesNoReturn()
    {
        Assert.Empty(GetMethod(typeof(RefOutSamples), "Nothing").Returns);
    }

    [Fact]
    public void ParamsParameterBecomesVariadic()
    {
        ParameterModel parameter = Assert.Single(GetMethod(typeof(RefOutSamples), "Sum").Parameters);

        Assert.True(parameter.IsVariadic);
        Assert.Equal("System.Int32", Assert.IsType<NamedTypeRef>(parameter.Type).Name);
    }

    [Fact]
    public void OptionalParameterUsesIsOptional()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Optional");

        Assert.False(method.Parameters[0].IsOptional);
        Assert.True(method.Parameters[1].IsOptional);
    }

    [Fact]
    public void GenericMethodEmitsLeadingTypeArguments()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Identity");

        GenericParameterModel generic = Assert.Single(method.GenericParameters);
        Assert.Equal("T", generic.Name);
        Assert.Null(generic.Constraint);
        Assert.Equal(2, method.Parameters.Count);
        Assert.Equal("generic0", method.Parameters[0].Name);
        Assert.Equal("userdata", Assert.IsType<NamedTypeRef>(method.Parameters[0].Type).Name);
    }

    [Fact]
    public void EventsAreNotEmittedAsMembers()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(EventSamples));

        Assert.DoesNotContain(members, member => member.Name is "ReferenceTyped" or "ValueTyped");
        Assert.Contains(members, member => member.Name == "Touch");
    }

    [Fact]
    public void StringIndexerIsKept()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(IndexerSamples));

        Assert.Contains(members, member => member is IndexerModel indexer
            && indexer.KeyType is NamedTypeRef { Name: "System.String" });
        Assert.Contains(members, member => member is IndexerModel indexer
            && indexer.KeyType is NamedTypeRef { Name: "System.Int32" });
    }

    [Fact]
    public void OnlyFiveOperatorsAreEmitted()
    {
        string[] operators = [.. Collect(typeof(OperatorSamples)).OfType<OperatorModel>().Select(model => model.Operator)];

        Assert.Equal(4, operators.Length);
        Assert.Contains("add", operators);
        Assert.Contains("sub", operators);
        Assert.Contains("mul", operators);
        Assert.Contains("unm", operators);
        Assert.DoesNotContain("mod", operators);
        Assert.DoesNotContain("len", operators);
    }

    [Fact]
    public void OperatorWithNonDeclaringFirstParameterIsSkipped()
    {
        Assert.Empty(Collect(typeof(OddOperatorSamples)).OfType<OperatorModel>());
    }

    [Fact]
    public void NonPublicMembersAreKeptWhenRequested()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(VisibilitySamples), includeNonPublic: true);

        Assert.Contains(members, member => member.Name == "PrivateValue");
        Assert.Contains(members, member => member is FieldModel { Access: MemberAccess.Package });
    }

    [Fact]
    public void NonPublicMembersAreDroppedWhenNotRequested()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(VisibilitySamples), includeNonPublic: false);

        Assert.DoesNotContain(members, member => member.Name == "PrivateValue");
        Assert.Contains(members, member => member.Name == "Exposed");
    }

    private static MethodModel GetMethod(Type type, string name) =>
        Assert.Single(Collect(type).OfType<MethodModel>(), method => method.Name == name);

    private static IReadOnlyList<MemberModel> Collect(Type type, bool includeNonPublic = true)
    {
        RestrictionSet restrictions = new([]);
        TypeRefCache cache = new();
        ReferencedTypeCollector referenced = new();
        TypeRefResolver resolver = new(cache, referenced);
        MemberCollector collector = new(resolver, restrictions, includeNonPublic);

        return collector.Collect(type);
    }
}

public sealed class EventSamples
{
    public event EventHandler? ReferenceTyped;

    public event Action<int>? ValueTyped;

    public void Touch()
    {
        ReferenceTyped?.Invoke(this, EventArgs.Empty);
        ValueTyped?.Invoke(0);
    }
}
