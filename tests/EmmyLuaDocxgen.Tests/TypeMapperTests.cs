using System.Reflection;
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
    public void MapsPointerTypesToUserdata()
    {
        Assert.Equal("userdata", Print(typeof(int).MakePointerType()));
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
    public void MapsGenericTypesToGenericNames()
    {
        Assert.Equal("System.Collections.Generic.List<integer>", Print(typeof(List<int>)));
        Assert.Equal("System.Collections.Generic.List", _mapper.GetQualifiedTypeName(typeof(List<int>)));
        Assert.Equal(
            "System.Collections.Generic.Dictionary<string, integer>",
            Print(typeof(Dictionary<string, int>)));
        Assert.Equal("System.Threading.Tasks.Task<integer>", Print(typeof(Task<int>)));
        Assert.Equal(
            "System.Collections.Generic.KeyValuePair<string, integer>",
            Print(typeof(KeyValuePair<string, int>)));
        Assert.Equal("System.ValueTuple<integer, string>", Print(typeof((int, string))));
        Assert.Equal("System.Collections.Generic.List<integer | nil>", Print(typeof(List<int?>)));
        Assert.Equal("System.Collections.Generic.List<integer>[]", Print(typeof(List<int>[])));
    }

    [Fact]
    public void MapsGenericParametersToAllocatedNames()
    {
        var definition = typeof(GenericBox<>);
        Type parameter = definition.GetGenericArguments()[0];

        Assert.Equal("T", _mapper.GetGenericParameterNames(definition).Single());
        Assert.Equal("T", _mapper.GetGenericParameterName(parameter));
        Assert.Equal("T", Print(parameter));
        Assert.Equal(
            "EmmyLuaDocxgen.Tests.TypeMapperTests.GenericBox<integer>",
            Print(typeof(GenericBox<int>)));
    }

    [Fact]
    public void RenamesMethodGenericParametersThatCollideWithClassParameters()
    {
        MethodInfo method = typeof(Colliding<>).GetMethod(nameof(Colliding<>.Echo))!;

        Assert.Equal("T", _mapper.GetGenericParameterNames(typeof(Colliding<>)).Single());
        Assert.Equal("T2", _mapper.GetMethodGenericParameterNames(method).Single());
        Assert.Equal("T2", _mapper.GetGenericParameterName(method.GetGenericArguments()[0]));
    }

    [Fact]
    public void RegistersUndocumentedExternalTypes()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(List<int>));
        mapper.MapRequired(typeof(Dictionary<string, int>));
        mapper.MapRequired(typeof(DateTime));
        mapper.MapRequired(typeof(Exception));
        mapper.MapRequired(typeof(DayOfWeek));
        mapper.MapRequired(typeof(Task));
        mapper.MapRequired(typeof(Task<int>));
        mapper.MapRequired(typeof(ValueType));

        var stubs = registry.GetStubs();

        Assert.Contains(stubs, stub =>
            stub.Name == "System.Collections.Generic.List" && stub.GenericParameters.SequenceEqual(["T"]));
        Assert.Contains(stubs, stub =>
            stub.Name == "System.Collections.Generic.Dictionary" && stub.GenericParameters.SequenceEqual(["TKey", "TValue"]));
        Assert.Contains(stubs, stub => stub.Name == "System.DateTime" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.Exception" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.DayOfWeek" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.Threading.Tasks.Task" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.Threading.Tasks.Task" && stub.GenericParameters.Count == 1);
        Assert.Contains(stubs, stub => stub.Name == "System.ValueType" && stub.GenericParameters.Count == 0);
    }

    [Fact]
    public void SkipsStubsForDocumentedTypeNames()
    {
        var registry = new ExternalTypeRegistry(["System.DateTime", "System.Collections.Generic.List"]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(DateTime));
        mapper.MapRequired(typeof(List<int>));

        Assert.Empty(registry.GetStubs());
    }

    [Fact]
    public void DoesNotRegisterPrimitivesDelegatesNullableArraysOrGenericParameters()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);
        Type genericParameter = typeof(GenericBox<>).GetGenericArguments()[0];

        mapper.MapRequired(typeof(int));
        mapper.MapRequired(typeof(object));
        mapper.MapRequired(typeof(int?));
        mapper.MapRequired(typeof(Func<int, string>));
        mapper.MapRequired(typeof(int[]));
        mapper.MapRequired(typeof(int).MakePointerType());
        mapper.MapRequired(genericParameter);

        Assert.Empty(registry.GetStubs());
    }

    [Fact]
    public void SortsExternalStubsByNameThenArity()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(Task<int>));
        mapper.MapRequired(typeof(DateTime));
        mapper.MapRequired(typeof(Task));

        var stubs = registry.GetStubs();

        Assert.Equal(
            ["System.DateTime", "System.Threading.Tasks.Task", "System.Threading.Tasks.Task"],
            stubs.Select(stub => stub.Name));
        Assert.Equal([0, 0, 1], stubs.Select(stub => stub.GenericParameters.Count));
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

    private sealed class GenericBox<T>
    {
        public T Value { get; set; } = default!;
    }

#pragma warning disable CS0693
    private sealed class Colliding<T>
    {
        public T Echo<T>(T value) => value;
    }
#pragma warning restore CS0693

    private sealed class Outer
    {
        public sealed class Inner
        {
        }
    }
}
