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
    public void AcceptsGenericDeclarations()
    {
        var file = CreateFile(
            new LuaClass
            {
                Name = "Example.Types.Pair",
                GenericParameters = ["TKey", "TValue"],
                BaseTypes = [new LuaGenericType("Example.Types.Box", [new LuaNameType("TKey")])],
                Fields =
                [
                    new LuaFieldTag("Key", new LuaNameType("TKey"), LuaAccessModifier.Public),
                    new LuaFieldTag(
                        "Values",
                        new LuaGenericType("System.Collections.Generic.List", [new LuaNameType("TValue")]),
                        LuaAccessModifier.Public)
                ],
                Methods =
                [
                    new LuaMethod
                    {
                        Name = "Map",
                        GenericParameters = [new LuaGenericParameter("TResult", new LuaNameType("Example.Core.IEntity"))],
                        Parameters = [new LuaParameter("value", new LuaNameType("TValue"))],
                        ReturnTypes = [new LuaReturnType(new LuaGenericType("Example.Types.Box", [new LuaNameType("TResult")]))]
                    }
                ]
            },
            new LuaDelegateAlias
            {
                Name = "Example.Delegates.GenericFactory",
                GenericParameters = ["T"],
                Signature = new LuaFunctionType([], [new LuaReturnType(new LuaNameType("T"))])
            });

        LuaDocValidator.Validate(file);
    }

    [Fact]
    public void RejectsDuplicateGenericParameters()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Types.Pair",
            GenericParameters = ["T", "T"]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsGenericTypesWithoutArguments()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Types.Holder",
            Fields = [new LuaFieldTag("Value", new LuaGenericType("Example.Types.Box", []), LuaAccessModifier.Public)]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void RejectsInvalidGenericTypeArguments()
    {
        var file = CreateFile(new LuaClass
        {
            Name = "Example.Types.Holder",
            Fields =
            [
                new LuaFieldTag(
                    "Value",
                    new LuaGenericType("Example.Types.Box", [new LuaNameType("Example.Core.Invalid Name")]),
                    LuaAccessModifier.Public)
            ]
        });

        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(file));
    }

    [Fact]
    public void AcceptsExternalClassStubs()
    {
        LuaDocValidator.Validate(new LuaGlobal
        {
            ExternalTypes =
            [
                new LuaClassStub { Name = "System.DateTime" },
                new LuaClassStub
                {
                    Name = "System.Collections.Generic.List",
                    GenericParameters = ["T"]
                }
            ]
        });
    }

    [Fact]
    public void RejectsExternalClassStubsWithDuplicateGenericParameters()
    {
        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(new LuaGlobal
        {
            ExternalTypes =
            [
                new LuaClassStub
                {
                    Name = "Example.Types.Pair",
                    GenericParameters = ["T", "T"]
                }
            ]
        }));
    }

    [Fact]
    public void RejectsExternalClassStubsWithInvalidNames()
    {
        Assert.Throws<LuaDocValidationException>(() => LuaDocValidator.Validate(new LuaGlobal
        {
            ExternalTypes = [new LuaClassStub { Name = "System.DateTime: Invalid" }]
        }));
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
