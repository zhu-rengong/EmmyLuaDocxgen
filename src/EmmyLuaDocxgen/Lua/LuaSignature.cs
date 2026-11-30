namespace EmmyLuaDocxgen.Lua;

internal sealed record LuaGenericParameter(string Name, LuaTypeExpr? Constraint);

internal sealed record LuaParameter(string Name, LuaTypeExpr Type, bool IsOptional = false, bool IsVariadic = false);

internal sealed record LuaReturnType(LuaTypeExpr Type, string? Name = null);
