using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Doc;
using EmmyLuaDocxgen.Lua.Printing;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaSourcePrinterTests
{
    private readonly LuaSourcePrinter _printer = new();

    [Fact]
    public void PrintsHeaderAndBindsClassDocBlockToTypeTable()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.GameMath",
            Fields = [new LuaFieldTag("MaxLevel", new LuaNameType("integer"), LuaAccessModifier.Public)],
            Operators = [new LuaOperatorTag("add", new LuaNameType("integer"), new LuaNameType("Example.Core.GameMath"))]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@class Example.Core.GameMath",
            "---@field MaxLevel integer",
            "---@operator add(integer): Example.Core.GameMath",
            "CS.Example.Core.GameMath = {}");

        Assert.Equal(expected, Print(luaClass));
    }

    [Fact]
    public void PrintsMembersSeparatedBySingleBlankLine()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.Entity",
            Fields = [new LuaFieldTag("Id", new LuaNameType("integer"), LuaAccessModifier.Public)],
            Indexers = [new LuaIndexFieldTag(new LuaNameType("integer"), new LuaNameType("string"))],
            Methods =
            [
                new LuaMethod
                {
                    Name = "TakeDamage",
                    IsNodiscard = true,
                    Parameters = [new LuaParameter("amount", new LuaNameType("integer"))],
                    ReturnTypes = [new LuaReturnType(new LuaNameType("integer"))]
                }
            ],
            Constructors =
            [
                new LuaConstructor
                {
                    Parameters = [new LuaParameter("x", new LuaNameType("integer"))],
                    ReturnTypes = [new LuaReturnType(new LuaNameType("Example.Core.Entity"))]
                }
            ]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@class Example.Core.Entity",
            "---@field Id integer",
            "---@field [integer] string",
            "CS.Example.Core.Entity = {}",
            string.Empty,
            "---@nodiscard",
            "---@param amount integer",
            "---@return integer",
            "function CS.Example.Core.Entity.TakeDamage(amount) end",
            string.Empty,
            "---@param x integer",
            "---@return Example.Core.Entity",
            "function CS.Example.Core.Entity.__new(x) end");

        Assert.Equal(expected, Print(luaClass));
    }

    [Fact]
    public void PrintsCallableTagsInFixedOrder()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.Entity",
            Methods =
            [
                new LuaMethod
                {
                    Name = "Create",
                    IsDeprecated = true,
                    IsAsync = true,
                    IsNodiscard = true,
                    AccessModifier = LuaAccessModifier.Private,
                    GenericParameters = [new LuaGenericParameter("T", new LuaNameType("Example.Core.Entity"))],
                    Overloads =
                    [
                        new LuaFunctionType(
                            [new LuaParameter("value", new LuaNameType("integer"))],
                            [new LuaReturnType(new LuaNameType("T"))])
                    ],
                    Parameters =
                    [
                        new LuaParameter("generic0", new LuaNameType("userdata")),
                        new LuaParameter("name", new LuaNameType("string"), IsOptional: true)
                    ],
                    ReturnTypes = [new LuaReturnType(new LuaNameType("T"))]
                }
            ]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@class Example.Core.Entity",
            "CS.Example.Core.Entity = {}",
            string.Empty,
            "---@private",
            "---@deprecated",
            "---@nodiscard",
            "---@async",
            "---@generic T : Example.Core.Entity",
            "---@overload fun(value: integer): T",
            "---@param generic0 userdata",
            "---@param name? string",
            "---@return T",
            "function CS.Example.Core.Entity.Create(generic0, name) end");

        Assert.Equal(expected, Print(luaClass));
    }

    [Fact]
    public void PrintsVariadicAndNamedReturnTags()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Battle.BattleField",
            Methods =
            [
                new LuaMethod
                {
                    Name = "TryTake",
                    Parameters = [new LuaParameter("values", new LuaNameType("integer"), IsVariadic: true)],
                    ReturnTypes =
                    [
                        new LuaReturnType(new LuaNameType("boolean")),
                        new LuaReturnType(new LuaNameType("Example.Battle.BattleEntity"), "entity")
                    ]
                }
            ]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@class Example.Battle.BattleField",
            "CS.Example.Battle.BattleField = {}",
            string.Empty,
            "---@param ... integer",
            "---@return boolean",
            "---@return Example.Battle.BattleEntity # entity",
            "function CS.Example.Battle.BattleField.TryTake(...) end");

        Assert.Equal(expected, Print(luaClass));
    }

    [Fact]
    public void PrintsEnumTableWithTrailingComma()
    {
        var luaEnum = new LuaEnum
        {
            Name = "Example.Battle.DamageType",
            Members = [new LuaEnumMember("Physical", "0"), new LuaEnumMember("Fire", "1")]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@enum Example.Battle.DamageType",
            "CS.Example.Battle.DamageType = {",
            "    Physical = 0,",
            "    Fire = 1,",
            "}");

        Assert.Equal(expected, Print(luaEnum));
    }

    [Fact]
    public void PrintsEmptyEnumAsBareTable()
    {
        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@enum Example.Battle.DamageType",
            "CS.Example.Battle.DamageType = {}");

        Assert.Equal(expected, Print(new LuaEnum { Name = "Example.Battle.DamageType" }));
    }

    [Fact]
    public void PrintsDelegateAsFunctionAlias()
    {
        var alias = new LuaDelegateAlias
        {
            Name = "Example.Core.EntityFilter",
            Signature = new LuaFunctionType(
                [
                    new LuaParameter("entity", new LuaNameType("Example.Core.IEntity")),
                    new LuaParameter("minLevel", new LuaNameType("integer"), IsOptional: true)
                ],
                [new LuaReturnType(new LuaNameType("boolean"))])
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@alias Example.Core.EntityFilter fun(entity: Example.Core.IEntity, minLevel?: integer): boolean");

        Assert.Equal(expected, Print(alias));
    }

    [Fact]
    public void PrintsTypeExpressionsWithParenthesesByPosition()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.TypeShape",
            Fields =
            [
                new LuaFieldTag(
                    "Union",
                    new LuaUnionType([new LuaNameType("integer"), new LuaNameType("nil")]),
                    LuaAccessModifier.Public),
                new LuaFieldTag(
                    "Function",
                    new LuaFunctionType([], [new LuaReturnType(new LuaNameType("integer"))]),
                    LuaAccessModifier.Public),
                new LuaFieldTag(
                    "Functions",
                    new LuaArrayType(new LuaFunctionType([], [new LuaReturnType(new LuaNameType("integer"))])),
                    LuaAccessModifier.Public),
                new LuaFieldTag(
                    "Map",
                    new LuaTableType(
                        new LuaNameType("string"),
                        new LuaUnionType([new LuaNameType("integer"), new LuaNameType("nil")])),
                    LuaAccessModifier.Public),
                new LuaFieldTag(
                    "Factory",
                    new LuaFunctionType(
                        [],
                        [new LuaReturnType(new LuaArrayType(new LuaFunctionType([], [new LuaReturnType(new LuaNameType("integer"))])))]),
                    LuaAccessModifier.Public)
            ]
        };

        var expected = Lines(
            "---@meta",
            "--- Auto-generated from Example",
            "--- Namespace: Example.Core",
            string.Empty,
            "---@class Example.Core.TypeShape",
            "---@field Union integer | nil",
            "---@field Function fun(): integer",
            "---@field Functions (fun(): integer)[]",
            "---@field Map { [string]: integer | nil }",
            "---@field Factory fun(): ((fun(): integer)[])",
            "CS.Example.Core.TypeShape = {}");

        Assert.Equal(expected, Print(luaClass));
    }

    [Fact]
    public void PrintsNamespacePlaceholderForGlobalTypes()
    {
        var file = new LuaFile
        {
            AssemblyName = "Example",
            Namespace = new LuaNamespace { Name = string.Empty, LuaTypes = [new LuaEnum { Name = "DamageType" }] }
        };

        Assert.Contains("--- Namespace: -", _printer.PrintFile(file), StringComparison.Ordinal);
    }

    [Fact]
    public void UsesLfEndingsAndSingleTrailingNewline()
    {
        var output = Print(new LuaClass { Name = "Example.Core.Entity" });

        Assert.DoesNotContain('\r', output);
        Assert.EndsWith("\n", output, StringComparison.Ordinal);
        Assert.False(output.EndsWith("\n\n", StringComparison.Ordinal));
    }

    private static string Lines(params string[] lines) => string.Join('\n', lines) + "\n";

    private string Print(params LuaType[] luaTypes) => _printer.PrintFile(new LuaFile
    {
        AssemblyName = "Example",
        Namespace = new LuaNamespace { Name = "Example.Core", LuaTypes = [.. luaTypes] }
    });
}
