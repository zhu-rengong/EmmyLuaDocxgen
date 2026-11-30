using System.Reflection;

namespace EmmyLuaDocxgen.Model;

internal static class TypeIdentity
{
    public const string ValueRoot = "CS";

    public static string GetDocumentName(Type type)
    {
        List<string> parts = [];

        if (type.Namespace is string namespaceName)
        {
            parts.AddRange(namespaceName.Split('.'));
        }

        parts.AddRange(GetNestingPath(type, StripArity));

        return string.Join('.', parts);
    }

    public static string GetValuePath(string documentName) => $"{ValueRoot}.{documentName}";

    public static string GetClrName(Type type)
    {
        string nested = string.Join('+', GetNestingPath(type, name => name));

        return type.Namespace is string namespaceName ? $"{namespaceName}.{nested}" : nested;
    }

    public static string GetNamespace(Type type) => type.DeclaringType is { } declaring
        ? GetNamespace(declaring)
        : type.Namespace ?? string.Empty;

    public static string StripArity(string name)
    {
        int index = name.IndexOf('`', StringComparison.Ordinal);

        return index < 0 ? name : name[..index];
    }

    private static List<string> GetNestingPath(Type type, Func<string, string> transform)
    {
        List<Type> declaringTypes = [];

        for (Type? current = type.DeclaringType; current is not null; current = current.DeclaringType)
        {
            declaringTypes.Add(current);
        }

        List<string> nested = [];

        for (int index = declaringTypes.Count - 1; index >= 0; index--)
        {
            nested.Add(transform(declaringTypes[index].Name));
        }

        nested.Add(transform(type.Name));

        return nested;
    }
}
