using System.Collections;
using EmmyLuaDocxgen.Interop;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class ValueShapeTests
{
    [Fact]
    public void ListMapsToArray()
    {
        Assert.IsType<ArrayTypeRef>(Resolve(typeof(List<int>)));
    }

    [Fact]
    public void DictionaryMapsToMap()
    {
        MapTypeRef map = Assert.IsType<MapTypeRef>(Resolve(typeof(Dictionary<string, int>)));

        Assert.Equal("string", Assert.IsType<NamedTypeRef>(map.Key).Name);
        Assert.Equal("integer", Assert.IsType<NamedTypeRef>(map.Value).Name);
    }

    [Fact]
    public void NonListEnumerableMapsToIterator()
    {
        Assert.IsType<FunctionTypeRef>(Resolve(typeof(IEnumerable<int>)));
    }

    [Fact]
    public void ArrayMapsToArray()
    {
        Assert.IsType<ArrayTypeRef>(Resolve(typeof(int[])));
    }

    [Fact]
    public void NullableMapsToUnionWithNil()
    {
        UnionTypeRef union = Assert.IsType<UnionTypeRef>(Resolve(typeof(int?)));

        Assert.Equal(2, union.Members.Count);
        Assert.Equal("nil", Assert.IsType<NamedTypeRef>(union.Members[1]).Name);
    }

    [Fact]
    public void UnsignedLongMapsToString()
    {
        Assert.Equal("string", Assert.IsType<NamedTypeRef>(Resolve(typeof(ulong))).Name);
    }

    [Fact]
    public void ObjectMapsToAny()
    {
        Assert.Equal("any", Assert.IsType<NamedTypeRef>(Resolve(typeof(object))).Name);
    }

    [Fact]
    public void PointerMapsToUserdata()
    {
        Assert.Equal("userdata", Assert.IsType<NamedTypeRef>(Resolve(typeof(int).MakePointerType())).Name);
    }

    [Fact]
    public void DelegateMapsToFunction()
    {
        FunctionTypeRef function = Assert.IsType<FunctionTypeRef>(Resolve(typeof(Func<int, string>)));

        ParameterModel parameter = Assert.Single(function.Parameters);
        Assert.Equal("integer", Assert.IsType<NamedTypeRef>(parameter.Type).Name);
        Assert.Equal("string", Assert.IsType<NamedTypeRef>(Assert.Single(function.Returns)).Name);
    }

    [Fact]
    public void GenericTypeKeepsDefinitionParameterNames()
    {
        ReferencedTypeCollector referenced = new();
        TypeRefResolver resolver = new(new TypeRefCache(), referenced);

        GenericTypeRef generic = Assert.IsType<GenericTypeRef>(resolver.Resolve(typeof(KeyValuePair<int, string>)));
        TypeModel placeholder = Assert.Single(referenced.Build(new HashSet<string>(StringComparer.Ordinal)));

        Assert.Equal("CS.System.Collections.Generic.KeyValuePair", generic.Name);
        Assert.Equal(["TKey", "TValue"], placeholder.GenericParameters);
    }

    private static LuaTypeRef Resolve(Type type)
    {
        TypeRefResolver resolver = new(new TypeRefCache(), new ReferencedTypeCollector());

        return resolver.Resolve(type);
    }
}
