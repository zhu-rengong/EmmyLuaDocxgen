using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Tests;

public sealed class TypeIdentityTests
{
    [Fact]
    public void NestedTypeUsesDotNotationInDocumentName()
    {
        Type nested = typeof(Outer).GetNestedType("Inner")!;

        Assert.Equal("CS.EmmyLuaDocxgen.Tests.TypeIdentityTests.Outer.Inner", TypeIdentity.GetDocumentName(nested));
    }

    [Fact]
    public void NestedTypeUsesPlusInClrName()
    {
        Type nested = typeof(Outer).GetNestedType("Inner")!;

        Assert.Equal("EmmyLuaDocxgen.Tests.TypeIdentityTests+Outer+Inner", TypeIdentity.GetClrName(nested));
    }

    [Fact]
    public void GenericTypeStripsArity()
    {
        Assert.Equal(
            "CS.EmmyLuaDocxgen.Tests.TypeIdentityTests.GenericShape",
            TypeIdentity.GetDocumentName(typeof(GenericShape<>)));
    }

    [Fact]
    public void GenericClrNameKeepsArity()
    {
        Assert.Equal(
            "EmmyLuaDocxgen.Tests.TypeIdentityTests+GenericShape`1",
            TypeIdentity.GetClrName(typeof(GenericShape<>)));
    }

    [Fact]
    public void NamespaceIgnoresDeclaringTypeName()
    {
        Type nested = typeof(Outer).GetNestedType("Inner")!;

        Assert.Equal(typeof(Outer).Namespace, TypeIdentity.GetNamespace(nested));
    }

    [Fact]
    public void TopLevelTypeUsesPlainNamespace()
    {
        Assert.Equal(
            "CS.EmmyLuaDocxgen.Tests.GlobalEntityMarker",
            TypeIdentity.GetDocumentName(typeof(GlobalEntityMarker)));
    }

    public sealed class Outer
    {
        public sealed class Inner
        {
            public int Value { get; set; }
        }
    }

    public sealed class GenericShape<T>
    {
        public T? Value { get; set; }
    }
}

public sealed class GlobalEntityMarker;
