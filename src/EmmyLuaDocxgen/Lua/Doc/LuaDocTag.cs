namespace EmmyLuaDocxgen.Lua.Doc;

internal abstract record LuaDocLine;

internal sealed record LuaDocText(string Text) : LuaDocLine;

internal abstract record LuaDocTag : LuaDocLine;

internal enum LuaMarker
{
    Meta,
    Deprecated,
    Nodiscard,
    Async
}

internal sealed record LuaMarkerTag(LuaMarker Marker) : LuaDocTag;

internal sealed record LuaVisibilityTag(LuaAccessModifier AccessModifier) : LuaDocTag;

internal sealed record LuaClassTag(
    string Name,
    IReadOnlyList<string> GenericParameters,
    IReadOnlyList<LuaTypeExpr> BaseTypes) : LuaDocTag;

internal sealed record LuaEnumTag(string Name) : LuaDocTag;

internal sealed record LuaAliasTag(string Name, IReadOnlyList<string> GenericParameters, LuaTypeExpr Type) : LuaDocTag;

internal sealed record LuaFieldTag(string Name, LuaTypeExpr Type, LuaAccessModifier AccessModifier) : LuaDocTag;

internal sealed record LuaIndexFieldTag(LuaTypeExpr KeyType, LuaTypeExpr ValueType) : LuaDocTag;

internal sealed record LuaParamTag(LuaParameter Parameter) : LuaDocTag;

internal sealed record LuaReturnTag(LuaReturnType ReturnType) : LuaDocTag;

internal sealed record LuaGenericTag(LuaGenericParameter Parameter) : LuaDocTag;

internal sealed record LuaOverloadTag(LuaFunctionType Function) : LuaDocTag;

internal sealed record LuaOperatorTag(string Operator, LuaTypeExpr? InputType, LuaTypeExpr ResultType) : LuaDocTag;
