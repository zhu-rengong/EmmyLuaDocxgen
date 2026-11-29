namespace EmmyLuaDocxgen.Lua.Doc;

public abstract record LuaDocLine;

public sealed record LuaDocText(string Text) : LuaDocLine;

public abstract record LuaDocTag : LuaDocLine;

public enum LuaMarker
{
    Meta,
    Deprecated,
    Nodiscard,
    Async
}

public sealed record LuaMarkerTag(LuaMarker Marker) : LuaDocTag;

public sealed record LuaVisibilityTag(LuaAccessModifier AccessModifier) : LuaDocTag;

public sealed record LuaClassTag(
    string Name,
    IReadOnlyList<string> GenericParameters,
    IReadOnlyList<LuaTypeExpr> BaseTypes) : LuaDocTag;

public sealed record LuaEnumTag(string Name) : LuaDocTag;

public sealed record LuaAliasTag(string Name, IReadOnlyList<string> GenericParameters, LuaTypeExpr Type) : LuaDocTag;

public sealed record LuaFieldTag(string Name, LuaTypeExpr Type, LuaAccessModifier AccessModifier) : LuaDocTag;

public sealed record LuaIndexFieldTag(LuaTypeExpr KeyType, LuaTypeExpr ValueType) : LuaDocTag;

public sealed record LuaParamTag(LuaParameter Parameter) : LuaDocTag;

public sealed record LuaReturnTag(LuaReturnType ReturnType) : LuaDocTag;

public sealed record LuaGenericTag(LuaGenericParameter Parameter) : LuaDocTag;

public sealed record LuaOverloadTag(LuaFunctionType Function) : LuaDocTag;

public sealed record LuaOperatorTag(string Operator, LuaTypeExpr? InputType, LuaTypeExpr ResultType) : LuaDocTag;
