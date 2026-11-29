using EmmyLuaDocxgen.Generation;
using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Tests;

public sealed class TypeGeneratorTests
{
    private readonly TypeGenerator _generator = new(new TypeMapper());

    [Fact]
    public void PrimitiveTypesInheritClrBaseAndLuaPrimitive()
    {
        Assert.Equal(["System.ValueType", "number"], GetBaseTypeNames(typeof(float)).Take(2));
        Assert.Equal(["System.ValueType", "integer"], GetBaseTypeNames(typeof(int)).Take(2));
        Assert.Equal(["System.ValueType", "integer"], GetBaseTypeNames(typeof(byte)).Take(2));
        Assert.Equal(["System.Object", "string"], GetBaseTypeNames(typeof(string)).Take(2));
        Assert.Equal(["System.ValueType", "string"], GetBaseTypeNames(typeof(char)).Take(2));
        Assert.Equal(["System.ValueType", "boolean"], GetBaseTypeNames(typeof(bool)).Take(2));
    }

    [Fact]
    public void ValueTypeInheritsObject()
    {
        Assert.Equal(["System.Object"], GetBaseTypeNames(typeof(ValueType)));
    }

    [Fact]
    public void ObjectHasNoBaseTypes()
    {
        Assert.Empty(GetBaseTypeNames(typeof(object)));
    }

    [Fact]
    public void ClassesInheritObject()
    {
        IReadOnlyList<string> baseTypeNames = GetBaseTypeNames(typeof(List<>));

        Assert.Equal("System.Object", baseTypeNames[0]);
    }

    [Fact]
    public void NonPrimitiveTypesDoNotInheritLuaPrimitives()
    {
        IReadOnlyList<string> stringBuilderBaseTypes = GetBaseTypeNames(typeof(System.Text.StringBuilder));

        Assert.Equal("System.Object", stringBuilderBaseTypes[0]);
        Assert.DoesNotContain("string", stringBuilderBaseTypes);

        IReadOnlyList<string> intPtrBaseTypes = GetBaseTypeNames(typeof(IntPtr));

        Assert.Equal("System.ValueType", intPtrBaseTypes[0]);
        Assert.DoesNotContain("integer", intPtrBaseTypes);
    }

    private IReadOnlyList<string> GetBaseTypeNames(Type type) =>
        Assert.IsType<LuaClass>(_generator.GenerateFromReflection(type))
            .BaseTypes
            .Select(baseType => LuaTypePrinter.Print(baseType, LuaTypePrecedence.Function))
            .ToList();
}
