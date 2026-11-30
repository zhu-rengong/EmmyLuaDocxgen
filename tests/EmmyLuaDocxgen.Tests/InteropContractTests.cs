using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class InteropContractTests
{
    [Fact]
    public void RefParameterProducesInputAndReturnSlot()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Increment");

        ParameterModel parameter = Assert.Single(method.Parameters);
        Assert.Equal("value", parameter.Name);
        Assert.Equal(2, method.Returns.Count);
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
    public void InjectedParametersAreRemoved()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Injected");

        Assert.Empty(method.Parameters);
        Assert.Single(method.Returns);
    }

    [Fact]
    public void ParamsParameterBecomesVariadic()
    {
        ParameterModel parameter = Assert.Single(GetMethod(typeof(RefOutSamples), "Sum").Parameters);

        Assert.True(parameter.IsVariadic);
        Assert.Equal(ParameterModel.VariadicName, parameter.Name);
    }

    [Fact]
    public void OptionalParameterUsesDefaultValue()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Optional");

        Assert.False(method.Parameters[0].IsOptional);
        Assert.True(method.Parameters[1].IsOptional);
    }

    [Fact]
    public void GenericMethodEmitsLeadingTypeArguments()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "Identity");

        Assert.Equal("T", Assert.Single(method.GenericParameters));
        Assert.Equal(2, method.Parameters.Count);
        Assert.Equal("generic0", method.Parameters[0].Name);
        Assert.Equal("userdata", Assert.IsType<NamedTypeRef>(method.Parameters[0].Type).Name);
    }

    [Fact]
    public void RefStructMemberIsMarkedUnavailable()
    {
        MethodModel method = GetMethod(typeof(RefOutSamples), "SpanParameter");

        Assert.NotNull(method.UnavailableReason);
        Assert.Empty(method.Parameters);
    }

    [Fact]
    public void EventWithValueTypeParameterIsRemoved()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(EventSamples));

        Assert.DoesNotContain(members, member => member.Name == "ValueTyped");
        Assert.Contains(members, member => member.Name == "ReferenceTyped");
    }

    [Fact]
    public void EventWithReturnValueIsRemoved()
    {
        Assert.DoesNotContain(Collect(typeof(EventSamples)), member => member.Name == "Returning");
    }

    [Fact]
    public void StringIndexerIsRemoved()
    {
        IReadOnlyList<MemberModel> members = Collect(typeof(IndexerSamples));

        Assert.DoesNotContain(members, member => member is IndexerModel indexer
            && indexer.KeyType is NamedTypeRef { Name: "string" });
        Assert.Contains(members, member => member is IndexerModel);
    }

    [Fact]
    public void LengthOrCountProducesLenOperator()
    {
        Assert.Contains(Collect(typeof(IndexerSamples)), member => member is OperatorModel { Operator: "len" });
    }

    [Fact]
    public void OnlyDispatchedOperatorsAreEmitted()
    {
        string[] operators = [.. Collect(typeof(OperatorSamples)).OfType<OperatorModel>().Select(model => model.Operator)];

        Assert.Contains("add", operators);
        Assert.Contains("sub", operators);
        Assert.Contains("unm", operators);
        Assert.Contains("mul", operators);
        Assert.Contains("len", operators);
        Assert.DoesNotContain("pow", operators);
        Assert.DoesNotContain("concat", operators);
        Assert.DoesNotContain("len|", operators);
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
