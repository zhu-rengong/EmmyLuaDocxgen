using System.Text;
using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Tests;

public sealed class TypeMapperTests
{
    private readonly TypeMapper _mapper = new();

    [Theory]
    [InlineData(typeof(bool), "boolean")]
    [InlineData(typeof(sbyte), "integer")]
    [InlineData(typeof(short), "integer")]
    [InlineData(typeof(int), "integer")]
    [InlineData(typeof(long), "integer")]
    [InlineData(typeof(byte), "integer")]
    [InlineData(typeof(ushort), "integer")]
    [InlineData(typeof(uint), "integer")]
    [InlineData(typeof(ulong), "integer")]
    [InlineData(typeof(float), "number")]
    [InlineData(typeof(double), "number")]
    [InlineData(typeof(decimal), "number")]
    [InlineData(typeof(char), "string")]
    [InlineData(typeof(string), "string")]
    [InlineData(typeof(StringBuilder), "string")]
    [InlineData(typeof(IntPtr), "integer")]
    [InlineData(typeof(UIntPtr), "integer")]
    [InlineData(typeof(object), "userdata")]
    public void MapsPrimitiveTypes(Type type, string expected)
    {
        Assert.Equal(expected, Print(type));
    }

    [Fact]
    public void MapsVoidToNull()
    {
        Assert.Null(_mapper.MapType(typeof(void)));
    }

    [Fact]
    public void RejectsUnmappableTypesThroughRequiredMapping()
    {
        Assert.Throws<InvalidOperationException>(() => _mapper.MapRequired(typeof(void)));
    }

    [Fact]
    public void MapsNullableTypes()
    {
        Assert.Equal("integer | nil", Print(typeof(int?)));
        Assert.Equal("(integer | nil)", Print(typeof(int?), LuaTypePrecedence.Atom));
    }

    [Fact]
    public void MapsArraysWithPrecedence()
    {
        Assert.Equal("integer[]", Print(typeof(int[])));
        Assert.Equal("(integer[])", Print(typeof(int[]), LuaTypePrecedence.Atom));
        Assert.Equal("(integer | nil)[]", Print(typeof(int?[])));
    }

    [Fact]
    public void MapsEnumsToQualifiedNames()
    {
        Assert.Equal("System.DayOfWeek", Print(typeof(DayOfWeek)));
        Assert.Equal("System.DayOfWeek", _mapper.GetQualifiedTypeName(typeof(DayOfWeek)));
    }

    [Fact]
    public void MapsDelegatesToFunctionTypes()
    {
        Assert.Equal("fun(arg: integer): string", Print(typeof(Func<int, string>)));
        Assert.Equal("fun(obj: integer)", Print(typeof(Action<int>)));
    }

    [Fact]
    public void MapsGenericCollectionsToCompositeTypes()
    {
        Assert.Equal("userdata | { [integer]: integer } | (fun(): integer)", Print(typeof(List<int>)));
        Assert.Equal("userdata", _mapper.GetQualifiedTypeName(typeof(List<int>)));
    }

    [Fact]
    public void BuildsQualifiedNamesForNestedTypes()
    {
        Assert.Equal("EmmyLuaDocxgen.Tests.TypeMapperTests.Outer.Inner", _mapper.GetQualifiedTypeName(typeof(Outer.Inner)));
    }

    [Fact]
    public void ResolvesCompatibleTypeNames()
    {
        Assert.True(_mapper.TryGetCompatibleTypeName(typeof(int), out var compatibleTypeName));
        Assert.Equal("integer", compatibleTypeName);

        Assert.False(_mapper.TryGetCompatibleTypeName(typeof(DateOnly), out _));
    }

    private string Print(Type type, LuaTypePrecedence minimumPrecedence = LuaTypePrecedence.Function) =>
        LuaTypePrinter.Print(_mapper.MapRequired(type), minimumPrecedence);

    private sealed class Outer
    {
        public sealed class Inner
        {
        }
    }
}
