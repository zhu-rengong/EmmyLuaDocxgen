using System.Reflection;
using System.Text;

namespace EmmyLuaDocxgen.Documentation;

internal static class DocumentationId
{
    public static string ForType(Type type) => "T:" + EncodeType(type);

    public static string ForMember(MemberInfo member) => member switch
    {
        Type type => ForType(type),
        MethodBase method => ForMethod(method),
        PropertyInfo property => ForProperty(property),
        FieldInfo field => "F:" + EncodeDeclaringType(field.DeclaringType!) + "." + field.Name,
        EventInfo eventInfo => "E:" + EncodeDeclaringType(eventInfo.DeclaringType!) + "." + eventInfo.Name,
        _ => string.Empty
    };

    public static string ForMethod(MethodBase method)
    {
        StringBuilder builder = new();

        builder.Append("M:");
        builder.Append(EncodeDeclaringType(method.DeclaringType!));
        builder.Append('.');

        if (method is ConstructorInfo)
        {
            builder.Append("#ctor");
        }
        else
        {
            builder.Append(method.Name);

            if (method.IsGenericMethod)
            {
                builder.Append("``");
                builder.Append(method.GetGenericArguments().Length);
            }
        }

        AppendParameters(builder, method.GetParameters());

        return builder.ToString();
    }

    public static string ForProperty(PropertyInfo property)
    {
        StringBuilder builder = new();

        builder.Append("P:");
        builder.Append(EncodeDeclaringType(property.DeclaringType!));
        builder.Append('.');
        builder.Append(property.Name);

        ParameterInfo[] indexParameters = property.GetIndexParameters();

        if (indexParameters.Length > 0)
        {
            AppendParameters(builder, indexParameters);
        }

        return builder.ToString();
    }

    private static void AppendParameters(StringBuilder builder, ParameterInfo[] parameters)
    {
        if (parameters.Length == 0)
        {
            return;
        }

        builder.Append('(');

        for (int index = 0; index < parameters.Length; index++)
        {
            if (index > 0)
            {
                builder.Append(',');
            }

            builder.Append(EncodeParameter(parameters[index].ParameterType));
        }

        builder.Append(')');
    }

    private static string EncodeParameter(Type type)
    {
        if (type.IsByRef)
        {
            return EncodeParameter(type.GetElementType()!) + "@";
        }

        if (type.IsArray)
        {
            StringBuilder builder = new(EncodeParameter(type.GetElementType()!));
            builder.Append('[');
            builder.Append(',', type.GetArrayRank() - 1);
            builder.Append(']');

            return builder.ToString();
        }

        return EncodeType(type);
    }

    private static string EncodeType(Type type)
    {
        if (type.IsGenericParameter)
        {
            return type.DeclaringMethod is not null
                ? $"``{type.GenericParameterPosition}"
                : $"`{type.GenericParameterPosition}";
        }

        if (type.IsGenericType)
        {
            Type definition = type.GetGenericTypeDefinition();
            string name = EncodeNamedType(definition);
            StringBuilder builder = new(name);
            builder.Append('{');

            Type[] arguments = type.GetGenericArguments();

            for (int index = 0; index < arguments.Length; index++)
            {
                if (index > 0)
                {
                    builder.Append(',');
                }

                builder.Append(EncodeType(arguments[index]));
            }

            builder.Append('}');

            return builder.ToString();
        }

        return EncodeNamedType(type);
    }

    private static string EncodeNamedType(Type type)
    {
        string? fullName = type.FullName;

        if (fullName is null)
        {
            return type.Name;
        }

        return fullName;
    }

    private static string EncodeDeclaringType(Type type) => type.FullName ?? type.Name;
}
