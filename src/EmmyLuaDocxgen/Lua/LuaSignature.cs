namespace EmmyLuaDocxgen.Lua;

public sealed record LuaGenericParameter(string Name, LuaTypeExpr? Constraint);

public sealed record LuaParameter(string Name, LuaTypeExpr Type, bool IsOptional = false, bool IsVariadic = false);

public sealed record LuaReturnType(LuaTypeExpr Type, string? Name = null);
