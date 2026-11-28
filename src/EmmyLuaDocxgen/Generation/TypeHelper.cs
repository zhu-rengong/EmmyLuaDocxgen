using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace EmmyLuaDocxgen.Generation;

internal static class TypeHelper
{
    public static bool IsCompilerGenerated(MemberInfo member) =>
        member.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false);

    public static bool IsCompilerGenerated(Type? type)
    {
        if (type == null)
        {
            return false;
        }

        return type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) || IsCompilerGenerated(type.DeclaringType);
    }

    public static bool IsGenericMethod(MethodInfo method) =>
        method.IsGenericMethodDefinition || method.ContainsGenericParameters;

    public static bool IsSupportedGenericMethod(MethodInfo method)
    {
        if (!IsGenericMethod(method))
        {
            return false;
        }

        var genericArguments = method.GetGenericArguments();
        var parameterTypes = method.GetParameters().Select(parameter => parameter.ParameterType).ToList();

        if (parameterTypes.Any(parameter => parameter.IsGenericTypeParameter))
        {
            return false;
        }

        foreach (Type genericArgument in genericArguments)
        {
            if (genericArgument.IsGenericTypeParameter)
            {
                return false;
            }

            if (!genericArgument.GenericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint)
                && (genericArgument.GetGenericParameterConstraints() is not Type[] constraints
                    || constraints.Length == 0
                    || constraints.Any(type => !type.IsClass)))
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsAsyncMethod(MethodInfo method) =>
        typeof(Task).IsAssignableFrom(method.ReturnType) ||
        method.CustomAttributes.Any(attribute => attribute.AttributeType == typeof(AsyncStateMachineAttribute));

    public static bool IsDelegateType(Type type) => typeof(Delegate).IsAssignableFrom(type);

    public static IEnumerable<Type> GetInheritanceHierarchy(this Type type)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            yield return current;
        }
    }

    public static bool ImplementsGenericInterface(this Type type, Type genericInterfaceDefinition, [NotNullWhen(true)] out Type? implementation)
    {
        if (!genericInterfaceDefinition.IsGenericTypeDefinition)
        {
            throw new ArgumentException("Must be a generic definition type!", nameof(genericInterfaceDefinition));
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == genericInterfaceDefinition)
        {
            implementation = type;
            return true;
        }

        foreach (var interfaceType in type.GetInterfaces())
        {
            if (interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == genericInterfaceDefinition)
            {
                implementation = interfaceType;
                return true;
            }
        }

        implementation = null;
        return false;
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
