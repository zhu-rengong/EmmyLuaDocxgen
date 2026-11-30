namespace EmmyLuaDocxgen.Lua;

internal enum LuaTypePrecedence
{
    Function,
    Union,
    Array,
    Atom
}

internal abstract record LuaTypeExpr
{
    public abstract LuaTypePrecedence Precedence { get; }
}

internal sealed record LuaNameType(string Name) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Atom;
}

internal sealed record LuaUnionType(IReadOnlyList<LuaTypeExpr> Members) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Union;
}

internal sealed record LuaArrayType(LuaTypeExpr ElementType) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Array;
}

internal sealed record LuaGenericType(string Name, IReadOnlyList<LuaTypeExpr> Arguments) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Atom;
}

internal sealed record LuaFunctionType(
    IReadOnlyList<LuaParameter> Parameters,
    IReadOnlyList<LuaReturnType> ReturnTypes) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Function;
}
