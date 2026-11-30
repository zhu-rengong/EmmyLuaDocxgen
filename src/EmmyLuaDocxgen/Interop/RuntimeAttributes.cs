using System.Reflection;

namespace EmmyLuaDocxgen.Interop;

internal static class RuntimeAttributes
{
    public const string CompilerGenerated = "System.Runtime.CompilerServices.CompilerGeneratedAttribute";
    public const string AsyncStateMachine = "System.Runtime.CompilerServices.AsyncStateMachineAttribute";
    public const string ParamArray = "System.ParamArrayAttribute";
    public const string Obsolete = "System.ObsoleteAttribute";
    public const string Extension = "System.Runtime.CompilerServices.ExtensionAttribute";
    public const string MoonSharpHidden = "MoonSharp.Interpreter.MoonSharpHiddenAttribute";
    public const string MoonSharpVisible = "MoonSharp.Interpreter.MoonSharpVisibleAttribute";
    public const string MoonSharpHideMember = "MoonSharp.Interpreter.MoonSharpHideMemberAttribute";
    public const string MoonSharpUserData = "MoonSharp.Interpreter.MoonSharpUserDataAttribute";

    public static bool HasDefaultValue(ParameterInfo parameter) =>
        parameter.Attributes.HasFlag(ParameterAttributes.HasDefault)
        && parameter.RawDefaultValue is not null
        && parameter.RawDefaultValue is not DBNull;

    public static bool HasAttribute(MemberInfo member, string attributeFullName) =>
        member.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == attributeFullName);

    public static bool HasAttribute(ParameterInfo parameter, string attributeFullName) =>
        parameter.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == attributeFullName);

    public static bool? GetMoonSharpVisibility(MemberInfo? member)
    {
        if (member is null)
        {
            return false;
        }

        bool? declared = null;

        foreach (CustomAttributeData attribute in member.CustomAttributes)
        {
            string? name = attribute.AttributeType.FullName;

            if (name == MoonSharpHidden)
            {
                return false;
            }

            if (name != MoonSharpVisible)
            {
                continue;
            }

            declared = attribute.ConstructorArguments is [{ Value: bool visible }]
                ? visible
                : true;
        }

        return declared;
    }

    public static IReadOnlyCollection<string> GetHiddenMemberNames(Type type)
    {
        HashSet<string> names = new(StringComparer.Ordinal);

        for (Type? current = type; current is not null; current = current.BaseType)
        {
            foreach (CustomAttributeData attribute in current.CustomAttributes)
            {
                if (attribute.AttributeType.FullName != MoonSharpHideMember)
                {
                    continue;
                }

                if (attribute.ConstructorArguments is [{ Value: string memberName }])
                {
                    names.Add(memberName);
                }
            }
        }

        return names;
    }
}
