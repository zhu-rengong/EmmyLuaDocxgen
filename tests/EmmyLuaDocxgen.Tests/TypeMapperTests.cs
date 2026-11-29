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
    [InlineData(typeof(bool), "System.Boolean")]
    [InlineData(typeof(sbyte), "System.SByte")]
    [InlineData(typeof(short), "System.Int16")]
    [InlineData(typeof(int), "System.Int32")]
    [InlineData(typeof(long), "System.Int64")]
    [InlineData(typeof(byte), "System.Byte")]
    [InlineData(typeof(ushort), "System.UInt16")]
    [InlineData(typeof(uint), "System.UInt32")]
    [InlineData(typeof(ulong), "System.UInt64")]
    [InlineData(typeof(float), "System.Single")]
    [InlineData(typeof(double), "System.Double")]
    [InlineData(typeof(decimal), "System.Decimal")]
    [InlineData(typeof(char), "System.Char")]
    [InlineData(typeof(string), "System.String")]
    [InlineData(typeof(StringBuilder), "System.Text.StringBuilder")]
    [InlineData(typeof(IntPtr), "System.IntPtr")]
    [InlineData(typeof(UIntPtr), "System.UIntPtr")]
    [InlineData(typeof(object), "System.Object")]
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
        Assert.Equal("System.Int32 | nil", Print(typeof(int?)));
        Assert.Equal("(System.Int32 | nil)", Print(typeof(int?), LuaTypePrecedence.Atom));
    }

    [Fact]
    public void MapsPointerTypesToUserdata()
    {
        Assert.Equal("userdata", Print(typeof(int).MakePointerType()));
    }

    [Fact]
    public void MapsArraysWithPrecedence()
    {
        Assert.Equal("System.Int32[]", Print(typeof(int[])));
        Assert.Equal("(System.Int32[])", Print(typeof(int[]), LuaTypePrecedence.Atom));
        Assert.Equal("(System.Int32 | nil)[]", Print(typeof(int?[])));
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
        Assert.Equal("fun(arg: System.Int32): System.String", Print(typeof(Func<int, string>)));
        Assert.Equal("fun(obj: System.Int32)", Print(typeof(Action<int>)));
    }

    [Fact]
    public void MapsGenericTypesToGenericNames()
    {
        Assert.Equal("System.Collections.Generic.List<System.Int32>", Print(typeof(List<int>)));
        Assert.Equal("System.Collections.Generic.List", _mapper.GetQualifiedTypeName(typeof(List<int>)));
        Assert.Equal(
            "System.Collections.Generic.Dictionary<System.String, System.Int32>",
            Print(typeof(Dictionary<string, int>)));
        Assert.Equal("System.Threading.Tasks.Task<System.Int32>", Print(typeof(Task<int>)));
        Assert.Equal(
            "System.Collections.Generic.KeyValuePair<System.String, System.Int32>",
            Print(typeof(KeyValuePair<string, int>)));
        Assert.Equal("System.ValueTuple<System.Int32, System.String>", Print(typeof((int, string))));
        Assert.Equal("System.Collections.Generic.List<System.Int32 | nil>", Print(typeof(List<int?>)));
        Assert.Equal("System.Collections.Generic.List<System.Int32>[]", Print(typeof(List<int>[])));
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
            "EmmyLuaDocxgen.Tests.TypeMapperTests.GenericBox<System.Int32>",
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
        var registry = new ExternalTypeRegistry(
            ["System.DateTime", "System.Collections.Generic.List", "System.Int32"]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(DateTime));
        mapper.MapRequired(typeof(List<int>));

        Assert.Empty(registry.GetStubs());
    }

    [Fact]
    public void RegistersPrimitiveAndObjectTypesAsExternal()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(int));
        mapper.MapRequired(typeof(bool));
        mapper.MapRequired(typeof(string));
        mapper.MapRequired(typeof(object));

        var stubs = registry.GetStubs();

        Assert.Contains(stubs, stub => stub.Name == "System.Int32" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.Boolean" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.String" && stub.GenericParameters.Count == 0);
        Assert.Contains(stubs, stub => stub.Name == "System.Object" && stub.GenericParameters.Count == 0);
    }

    [Fact]
    public void DoesNotRegisterPointerOrGenericParameterTypes()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);
        Type genericParameter = typeof(GenericBox<>).GetGenericArguments()[0];

        mapper.MapRequired(typeof(int).MakePointerType());
        mapper.MapRequired(genericParameter);

        Assert.Empty(registry.GetStubs());
    }

    [Fact]
    public void SortsExternalStubsByNameThenArity()
    {
        var registry = new ExternalTypeRegistry([]);
        var mapper = new TypeMapper(registry);

        mapper.MapRequired(typeof(Task<DateTime>));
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
    public void ResolvesLuaPrimitiveNames()
    {
        Assert.True(_mapper.TryGetLuaPrimitiveName(typeof(int), out var integerName));
        Assert.Equal("integer", integerName);

        Assert.True(_mapper.TryGetLuaPrimitiveName(typeof(float), out var numberName));
        Assert.Equal("number", numberName);

        Assert.True(_mapper.TryGetLuaPrimitiveName(typeof(string), out var stringName));
        Assert.Equal("string", stringName);

        Assert.False(_mapper.TryGetLuaPrimitiveName(typeof(object), out _));
        Assert.False(_mapper.TryGetLuaPrimitiveName(typeof(StringBuilder), out _));
        Assert.False(_mapper.TryGetLuaPrimitiveName(typeof(IntPtr), out _));
        Assert.False(_mapper.TryGetLuaPrimitiveName(typeof(DateOnly), out _));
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
