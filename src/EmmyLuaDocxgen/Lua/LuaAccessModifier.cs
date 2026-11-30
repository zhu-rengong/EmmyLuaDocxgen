using System.Reflection;

namespace EmmyLuaDocxgen.Lua;

internal enum LuaAccessModifier
{
    Unknown,
    Public,
    Private,
    Protected,
    Package
}

internal static class LuaAccessModifierExtensions
{
    public static string ToName(this LuaAccessModifier accessModifier) => accessModifier switch
    {
        LuaAccessModifier.Public => "public",
        LuaAccessModifier.Private => "private",
        LuaAccessModifier.Protected => "protected",
        LuaAccessModifier.Package => "package",
        _ => string.Empty
    };

    public static bool IsAnnotationRequired(this LuaAccessModifier accessModifier) =>
        accessModifier is LuaAccessModifier.Private or LuaAccessModifier.Protected or LuaAccessModifier.Package;

    public static LuaAccessModifier AccessModifierMappingToLua(this MemberInfo member) =>
        member switch
        {
            PropertyInfo { GetMethod: not null } property => property.GetMethod!.AccessModifierMappingToLua(),
            PropertyInfo { SetMethod: not null } property => property.SetMethod!.AccessModifierMappingToLua(),
            _ => MapFlags(member)
        };

    private static LuaAccessModifier MapFlags(MemberInfo member) => member switch
    {
        FieldInfo field => Map(
            field.IsPublic,
            field.IsPrivate,
            field.IsFamily,
            field.IsAssembly),
        MethodBase method => Map(
            method.IsPublic,
            method.IsPrivate,
            method.IsFamily,
            method.IsAssembly),
        _ => LuaAccessModifier.Unknown
    };

    private static LuaAccessModifier Map(bool isPublic, bool isPrivate, bool isFamily, bool isAssembly) =>
        isPublic ? LuaAccessModifier.Public
        : isPrivate ? LuaAccessModifier.Private
        : isFamily ? LuaAccessModifier.Protected
        : isAssembly ? LuaAccessModifier.Package
        : LuaAccessModifier.Unknown;
}
