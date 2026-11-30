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

    [Fact]
    public void KeepsEnumValuesAboveInt32Range()
    {
        var luaEnum = Assert.IsType<LuaEnum>(_generator.GenerateFromReflection(typeof(LargeEnum)));

        Assert.Equal(
            ["Zero", "BeyondInt32", "Max", "Min"],
            luaEnum.Members.Select(member => member.Name));
        Assert.Equal(
            ["0", "2147483648", "9223372036854775807", "-9223372036854775808"],
            luaEnum.Members.Select(member => member.Value));
    }

    [Fact]
    public void KeepsAccessibilityWhenSameNameMethodsDifferInVisibility()
    {
        var luaClass = Assert.IsType<LuaClass>(_generator.GenerateFromReflection(typeof(MixedVisibilitySample)));

        IReadOnlyList<LuaMethod> methods = luaClass.Methods.Where(candidate => candidate.Name == "Handle").ToList();

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, method => method.AccessModifier == LuaAccessModifier.Public);
        Assert.Contains(methods, method => method.AccessModifier == LuaAccessModifier.Private);
    }

    [Fact]
    public void RenamesParametersThatCollideWithSyntheticGenericArguments()
    {
        var luaClass = Assert.IsType<LuaClass>(_generator.GenerateFromReflection(typeof(SyntheticNameSample<>)));

        var method = Assert.Single(luaClass.Methods, candidate => candidate.Name == "Echo");
        Assert.Equal(["generic0", "generic02"], method.Parameters.Select(parameter => parameter.Name));
    }

    private IReadOnlyList<string> GetBaseTypeNames(Type type) =>
        Assert.IsType<LuaClass>(_generator.GenerateFromReflection(type))
            .BaseTypes
            .Select(baseType => LuaTypePrinter.Print(baseType, LuaTypePrecedence.Function))
            .ToList();

    private enum LargeEnum : long
    {
        Min = long.MinValue,
        Zero = 0,
        BeyondInt32 = (long)int.MaxValue + 1,
        Max = long.MaxValue
    }

    private interface IHandler
    {
        int Handle(string value);
    }

    private sealed class MixedVisibilitySample : IHandler
    {
        public int Handle(string value) => value.Length;

        int IHandler.Handle(string value) => value.Length;
    }

    private sealed class SyntheticNameSample<T>
    {
        public T Echo<TValue>(TValue generic0) => default!;
    }
}
