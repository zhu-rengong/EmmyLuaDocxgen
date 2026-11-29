namespace EmmyLuaDocxgen.Lua;

public enum LuaTypePrecedence
{
    Function,
    Union,
    Array,
    Atom
}

public abstract record LuaTypeExpr
{
    public abstract LuaTypePrecedence Precedence { get; }
}

public sealed record LuaNameType(string Name) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Atom;
}

public sealed record LuaUnionType(IReadOnlyList<LuaTypeExpr> Members) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Union;
}

public sealed record LuaArrayType(LuaTypeExpr ElementType) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Array;
}

public sealed record LuaTableType(LuaTypeExpr KeyType, LuaTypeExpr ValueType) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Atom;
}

public sealed record LuaGenericType(string Name, IReadOnlyList<LuaTypeExpr> Arguments) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Atom;
}

public sealed record LuaFunctionType(
    IReadOnlyList<LuaParameter> Parameters,
    IReadOnlyList<LuaReturnType> ReturnTypes) : LuaTypeExpr
{
    public override LuaTypePrecedence Precedence => LuaTypePrecedence.Function;
}
