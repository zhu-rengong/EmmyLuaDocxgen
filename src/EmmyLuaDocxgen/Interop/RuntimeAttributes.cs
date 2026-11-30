using System.Reflection;

namespace EmmyLuaDocxgen.Interop;

internal static class RuntimeAttributes
{
    public const string CompilerGenerated = "System.Runtime.CompilerServices.CompilerGeneratedAttribute";
    public const string AsyncStateMachine = "System.Runtime.CompilerServices.AsyncStateMachineAttribute";
    public const string ParamArray = "System.ParamArrayAttribute";
    public const string Obsolete = "System.ObsoleteAttribute";

    public static bool HasAttribute(MemberInfo member, string attributeFullName) =>
        member.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == attributeFullName);

    public static bool HasAttribute(ParameterInfo parameter, string attributeFullName) =>
        parameter.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == attributeFullName);
}
