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
    private const string ObjectTypeName = "System.Object";
    private const string GenericInterfaceDefinitionMismatch = "Must be a generic definition type!";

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

    public static bool IsObject(Type type) => type.FullName == ObjectTypeName;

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
            throw new ArgumentException(GenericInterfaceDefinitionMismatch, nameof(genericInterfaceDefinition));
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition().FullName == genericInterfaceDefinition.FullName)
        {
            implementation = type;
            return true;
        }

        foreach (var interfaceType in type.GetInterfaces())
        {
            if (interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition().FullName == genericInterfaceDefinition.FullName)
            {
                implementation = interfaceType;
                return true;
            }
        }

        implementation = null;
        return false;
    }

    public static string GetQualifiedTypeName(Type type) =>
        type.IsGenericType ? TypeMapper.UserdataTypeName : GetQualifiedTypeNameInternal(type);

    private static string GetQualifiedTypeNameInternal(Type type)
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
            names.Add(declaringType.Name);
        }

        names.Add(type.Name);

        return string.Join('.', names);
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
