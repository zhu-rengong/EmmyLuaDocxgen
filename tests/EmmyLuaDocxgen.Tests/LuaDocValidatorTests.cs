using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Doc;
using EmmyLuaDocxgen.Lua.Validation;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaDocValidatorTests
{
    [Fact]
    public void AcceptsConsistentDeclarations()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields = [new LuaFieldTag("Id", new LuaNameType("integer"), LuaAccessModifier.Public)],
            Methods =
            [
                new LuaMethod
                {
                    Name = "TakeDamage",
                    Parameters = [new LuaParameter("amount", new LuaNameType("integer"))],
                    ReturnTypes = [new LuaReturnType(new LuaNameType("integer"))]
                }
            ],
            Constructors = [new LuaConstructor()]
        });

        LuaDocValidator.Validate(file);
    }

    [Fact]
    public void AcceptsQuotedMemberNames()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields = [new LuaFieldTag("[\"Namespace.IFoo.Id\"]", new LuaNameType("integer"), LuaAccessModifier.Public)]
        });

        LuaDocValidator.Validate(file);
    }

    [Fact]
    public void RejectsEmptyTypeName()
    {
        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(CreateFile(new LuaClass())));
    }

    [Fact]
    public void RejectsNamesWithUnsupportedCharacters()
    {
        var file = CreateFile(new LuaClass { Name = "Example.Core.Entity: Base" });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsDuplicateFieldNames()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields =
            [
                new LuaFieldTag("Id", new LuaNameType("integer"), LuaAccessModifier.Public),
                new LuaFieldTag("Id", new LuaNameType("string"), LuaAccessModifier.Public)
            ]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsFieldAndMethodWithTheSameName()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields = [new LuaFieldTag("TakeDamage", new LuaNameType("integer"), LuaAccessModifier.Public)],
            Methods = [new LuaMethod { Name = "TakeDamage" }]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsNonIntegerEnumValues()
    {
        var file = CreateFile(new LuaEnum
        {
            Name = "Example.Battle.DamageType",
            Members = [new LuaEnumMember("Physical", "zero")]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsUnsupportedOperators()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Vector2Int",
            Operators = [new LuaOperatorTag("xor", null, new LuaNameType("Example.Core.Vector2Int"))]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsSingleMemberUnions()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields = [new LuaFieldTag("Id", new LuaUnionType([new LuaNameType("integer")]), LuaAccessModifier.Public)]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsInvalidGlobalNamespaceSegments()
    {
        Assert.Throws<LuaDocValidationException>(() =>
            LuaDocValidator.Validate(new LuaGlobal { Namespaces = ["Example Core"] }));
    }

    private static LuaFile CreateFile(params LuaType[] luaTypes) => new()
    {
        AssemblyName = "Example",
        Namespace = new LuaNamespace { Name = "Example.Core", LuaTypes = [.. luaTypes] }
    };
}
