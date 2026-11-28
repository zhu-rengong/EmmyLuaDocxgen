using EmmyLuaDocxgen.Lua;
using EmmyLuaDocxgen.Lua.Doc;

namespace EmmyLuaDocxgen.Tests;

public sealed class LuaDocBlockTests
{
    [Fact]
    public void FormatsTagsWithVisibilityAndIndexSignature()
    {
        var block = new LuaDocBlock()
            .Add(LuaDocTag.Meta())
            .Add(new LuaDocText("Auto-generated"))
            .Add(LuaDocTag.Class("Example.Core.Entity", ["Example.Core.IEntity"]))
            .Add(LuaDocTag.Field("_health", "integer", LuaAccessModifier.Private))
            .Add(LuaDocTag.Indexer("integer", "string"));

        var expected = string.Join(
            '\n',
            "---@meta",
            "--- Auto-generated",
            "---@class Example.Core.Entity: Example.Core.IEntity",
            "---@field private _health integer",
            "---@field [integer] string");

        Assert.Equal(expected, block.Generate());
    }

    [Fact]
    public void EmitsInstanceMethodWithDotCall()
    {
        var method = new LuaMethod
        {
            ClassName = "Example.Core.Entity",
            Name = "TakeDamage",
            IsNodiscard = true,
            Parameters = [new LuaParameter("amount", "integer")],
            ReturnTypes = [new LuaReturnType("integer")]
        };

        var expected = string.Join(
            '\n',
            "---@nodiscard",
            "---@param amount integer",
            "---@return integer",
            "function CS.Example.Core.Entity.TakeDamage(amount) end");

        Assert.Equal(expected, method.Generate());
    }

    [Fact]
    public void EmitsStaticAndInstanceMethodsWithTheSameShape()
    {
        var staticMethod = new LuaMethod
        {
            ClassName = "Example.Core.GameMath",
            Name = "Clamp",
            Parameters = [new LuaParameter("value", "integer")],
            ReturnTypes = [new LuaReturnType("integer")]
        };

        var instanceMethod = new LuaMethod
        {
            ClassName = "Example.Core.Entity",
            Name = "Heal",
            Parameters = [new LuaParameter("amount", "integer")]
        };

        Assert.Equal(
            string.Join('\n', "---@param value integer", "---@return integer", "function CS.Example.Core.GameMath.Clamp(value) end"),
            staticMethod.Generate());
        Assert.Equal(
            string.Join('\n', "---@param amount integer", "function CS.Example.Core.Entity.Heal(amount) end"),
            instanceMethod.Generate());
    }

    [Fact]
    public void OrdersTagsByVisibilityDeprecationNodiscardAsyncGenericOverloads()
    {
        var method = new LuaMethod
        {
            ClassName = "Example.Core.Entity",
            Name = "Create",
            IsDeprecated = true,
            IsAsync = true,
            IsNodiscard = true,
            AccessModifier = LuaAccessModifier.Private,
            GenericParameters = [new LuaGenericParameter("T", "Example.Core.Entity")],
            Overloads =
            [
                new LuaOverloadFunction
                {
                    Parameters = [new LuaParameter("value", "integer")],
                    ReturnTypes = [new LuaReturnType("T")]
                }
            ],
            Parameters = [new LuaParameter("generic0", "userdata"), new LuaParameter("name", "string", IsOptional: true)],
            ReturnTypes = [new LuaReturnType("T")]
        };

        var expected = string.Join(
            '\n',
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

        Assert.Equal(expected, method.Generate());
    }

    [Fact]
    public void EmitsConstructorAsNewMember()
    {
        var constructor = new LuaConstructor
        {
            ClassName = "Example.Core.Vector2Int",
            Parameters = [new LuaParameter("x", "integer"), new LuaParameter("y", "integer")],
            ReturnTypes = [new LuaReturnType("Example.Core.Vector2Int")]
        };

        var expected = string.Join(
            '\n',
            "---@param x integer",
            "---@param y integer",
            "---@return Example.Core.Vector2Int",
            "function CS.Example.Core.Vector2Int.__new(x, y) end");

        Assert.Equal(expected, constructor.Generate());
    }

    [Fact]
    public void BindsClassDocBlockToTypeTable()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.GameMath",
            Fields = [LuaDocTag.Field("MaxLevel", "integer", LuaAccessModifier.Public)],
            Operators = [LuaDocTag.Operator("add", "integer", "Example.Core.GameMath")]
        };

        var expected = string.Join(
            '\n',
            "---@class Example.Core.GameMath",
            "---@field MaxLevel integer",
            "---@operator add(integer): Example.Core.GameMath",
            "CS.Example.Core.GameMath = {}");

        Assert.Equal(expected, luaClass.Generate());
    }

    [Fact]
    public void EmitsDelegateAsFunctionAlias()
    {
        var alias = new LuaDelegateAlias
        {
            Name = "Example.Core.EntityFilter",
            Signature = "fun(entity: Example.Core.IEntity): boolean"
        };

        Assert.Equal("---@alias Example.Core.EntityFilter fun(entity: Example.Core.IEntity): boolean", alias.Generate());
    }

    [Fact]
    public void EmitsEnumTableWithTrailingComma()
    {
        var luaEnum = new LuaEnum
        {
            Name = "Example.Battle.DamageType",
            Members = [new LuaEnumMember("Physical", "0"), new LuaEnumMember("Fire", "1")]
        };

        var expected = string.Join(
            '\n',
            "---@enum Example.Battle.DamageType",
            "CS.Example.Battle.DamageType = {",
            "    Physical = 0,",
            "    Fire = 1,",
            "}");

        Assert.Equal(expected, luaEnum.Generate());
    }

    [Fact]
    public void EmitsDeprecatedClassBeforeClassTag()
    {
        var luaClass = new LuaClass
        {
            Name = "Example.Core.Legacy",
            IsDeprecated = true
        };

        var expected = string.Join(
            '\n',
            "---@deprecated",
            "---@class Example.Core.Legacy",
            "CS.Example.Core.Legacy = {}");

        Assert.Equal(expected, luaClass.Generate());
    }
}
