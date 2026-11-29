using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace EmmyLuaDocxgen.Generation;

internal static class TypeHelper
{
    private const string CompilerGeneratedAttributeName = "System.Runtime.CompilerServices.CompilerGeneratedAttribute";
    private const string AsyncStateMachineAttributeName = "System.Runtime.CompilerServices.AsyncStateMachineAttribute";
    private const string ParamArrayAttributeName = "System.ParamArrayAttribute";
    private const string ObsoleteAttributeName = "System.ObsoleteAttribute";
    private const string VoidTypeName = "System.Void";
    private const string TaskTypeName = "System.Threading.Tasks.Task";
    private const string DelegateTypeName = "System.Delegate";
    private const string NullableTypeName = "System.Nullable`1";

    public static bool HasCustomAttribute(MemberInfo member, string attributeFullName) =>
        HasCustomAttribute(member.CustomAttributes, attributeFullName);

    public static bool HasCustomAttribute(ParameterInfo parameter, string attributeFullName) =>
        HasCustomAttribute(parameter.CustomAttributes, attributeFullName);

    private static bool HasCustomAttribute(IEnumerable<CustomAttributeData> attributes, string attributeFullName)
    {
        foreach (var attribute in attributes)
        {
            Type? attributeType;

            try
            {
                attributeType = attribute.AttributeType;
            }
            catch (Exception)
            {
                continue;
            }

            if (attributeType.FullName == attributeFullName)
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsCompilerGenerated(MemberInfo member) => HasCustomAttribute(member, CompilerGeneratedAttributeName);

    public static bool IsCompilerGenerated(Type? type) =>
        type != null && (HasCustomAttribute(type, CompilerGeneratedAttributeName) || IsCompilerGenerated(type.DeclaringType));

    public static bool IsParamArray(ParameterInfo parameter) => HasCustomAttribute(parameter, ParamArrayAttributeName);

    public static bool IsObsolete(MemberInfo member) => HasCustomAttribute(member, ObsoleteAttributeName);

    public static bool IsVoid(Type type) => type.FullName == VoidTypeName;

    public static bool IsGenericMethod(MethodInfo method) => method.IsGenericMethod;

    public static bool IsAsyncMethod(MethodInfo method) =>
        IsAssignableTo(method.ReturnType, TaskTypeName) || HasCustomAttribute(method, AsyncStateMachineAttributeName);

    public static bool IsDelegateType(Type type) => IsAssignableTo(type, DelegateTypeName);

    public static bool IsNullable(Type type, [NotNullWhen(true)] out Type? underlyingType)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition().FullName == NullableTypeName)
        {
            underlyingType = type.GetGenericArguments()[0];
            return true;
        }

        underlyingType = null;
        return false;
    }

    public static bool IsAssignableTo(Type type, string baseTypeFullName)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            if (current.FullName == baseTypeFullName)
            {
                return true;
            }
        }

        return false;
    }

    public static string GetQualifiedTypeName(Type type) => GetTypeName(type, stripArity: true);

    public static string GetFilterName(Type type) => GetTypeName(type, stripArity: false);

    private static string GetTypeName(Type type, bool stripArity)
    {
        List<string> names = new(8);

        if (type.Namespace is string namespaceName)
        {
            names.AddRange(namespaceName.Split('.'));
        }

        Type? declaringType = type.DeclaringType;
        Stack<Type> declaringTypes = [];
        while (declaringType != null)
        {
            declaringTypes.Push(declaringType);
            declaringType = declaringType.DeclaringType;
        }

        while (declaringTypes.Count > 0)
        {
            declaringType = declaringTypes.Pop();
            names.Add(stripArity ? StripArity(declaringType.Name) : declaringType.Name);
        }

        names.Add(stripArity ? StripArity(type.Name) : type.Name);

        return string.Join('.', names);
    }

    private static string StripArity(string name)
    {
        int index = name.IndexOf('`', StringComparison.Ordinal);

        return index < 0 ? name : name[..index];
    }

    public static string GetSimpleMemberName(MemberInfo member)
    {
        var name = member.Name;
        var lastDot = name.LastIndexOf('.');
        return lastDot > 0 ? name.Substring(lastDot + 1) : name;
    }

    public static string GetComplexMemberNameIfNecessary(MemberInfo member)
    {
        var name = member.Name;
        if ("<.>".Any(name.Contains))
        {
            return @$"[""{member.Name}""]";
        }

        return member.Name;
    }
}
