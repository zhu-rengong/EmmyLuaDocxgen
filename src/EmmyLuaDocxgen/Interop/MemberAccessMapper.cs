using System.Reflection;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal static class MemberAccessMapper
{
    public static MemberAccess FromField(FieldInfo field) => Map(
        field.IsPublic,
        field.IsFamily,
        field.IsFamilyOrAssembly,
        field.IsAssembly);

    public static MemberAccess FromMethod(MethodBase method) => Map(
        method.IsPublic,
        method.IsFamily,
        method.IsFamilyOrAssembly,
        method.IsAssembly);

    public static MemberAccess FromMethodOrPublic(MethodInfo? method, MemberAccess fallback) =>
        method is null ? fallback : FromMethod(method);

    public static MemberAccess FromProperty(PropertyInfo property)
    {
        MethodInfo? getter = property.GetGetMethod(true);
        MethodInfo? setter = property.GetSetMethod(true);

        if (getter is not null)
        {
            return FromMethod(getter);
        }

        return setter is not null ? FromMethod(setter) : MemberAccess.Private;
    }

    public static MemberAccess FromEvent(EventInfo eventInfo)
    {
        MethodInfo? adder = eventInfo.GetAddMethod(true);

        return adder is not null ? FromMethod(adder) : MemberAccess.Private;
    }

    public static MemberAccess FromType(Type type) => Map(
        type.IsNestedPublic || type.IsPublic,
        type.IsNestedFamily,
        type.IsNestedFamORAssem,
        type.IsNestedAssembly || type.IsNestedFamANDAssem);

    private static MemberAccess Map(bool isPublic, bool isFamily, bool isFamilyOrAssembly, bool isAssembly) =>
        isPublic ? MemberAccess.Public
        : isFamily ? MemberAccess.Protected
        : isFamilyOrAssembly ? MemberAccess.Protected
        : isAssembly ? MemberAccess.Package
        : MemberAccess.Private;
}
