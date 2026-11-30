using System.Reflection;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal sealed class GenericNameAllocator
{
    private readonly Dictionary<MethodInfo, IReadOnlyList<string>> _methodParameterNames = [];
    private readonly Dictionary<Type, IReadOnlyList<string>> _typeParameterNames = [];
    private readonly Dictionary<Type, string> _parameterNames = [];

    public IReadOnlyList<string> GetTypeParameterNames(Type type) => GetTypeParameterNamesCore(type);

    public string GetParameterName(Type parameter)
    {
        if (_parameterNames.TryGetValue(parameter, out string? name))
        {
            return name;
        }

        if (parameter.DeclaringMethod is MethodInfo method)
        {
            GetMethodParameterNamesCore(method);
        }
        else if (parameter.DeclaringType is { } type)
        {
            GetTypeParameterNamesCore(type);
        }

        return _parameterNames.TryGetValue(parameter, out name) ? name : parameter.Name;
    }

    private IReadOnlyList<string> GetTypeParameterNamesCore(Type type)
    {
        if (_typeParameterNames.TryGetValue(type, out var names))
        {
            return names;
        }

        if (!type.IsGenericType)
        {
            return [];
        }

        Type[] arguments = type.GetGenericArguments();

        if (!arguments.All(argument => argument.IsGenericTypeParameter))
        {
            return [];
        }

        names = Allocate(arguments, new HashSet<string>(StringComparer.Ordinal));
        Register(arguments, names);
        _typeParameterNames[type] = names;

        return names;
    }

    private IReadOnlyList<string> GetMethodParameterNamesCore(MethodInfo method)
    {
        if (_methodParameterNames.TryGetValue(method, out var names))
        {
            return names;
        }

        if (!method.IsGenericMethod)
        {
            return [];
        }

        HashSet<string> reserved = method.DeclaringType is { } declaringType
            ? new HashSet<string>(GetTypeParameterNamesCore(declaringType), StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);

        Type[] arguments = method.GetGenericArguments();
        names = Allocate(arguments, reserved);
        Register(arguments, names);
        _methodParameterNames[method] = names;

        return names;
    }

    private void Register(IReadOnlyList<Type> parameters, IReadOnlyList<string> names)
    {
        for (int i = 0; i < parameters.Count; i++)
        {
            _parameterNames[parameters[i]] = names[i];
        }
    }

    private static IReadOnlyList<string> Allocate(IReadOnlyList<Type> parameters, HashSet<string> reserved)
    {
        List<string> names = new(parameters.Count);

        foreach (Type parameter in parameters)
        {
            string baseName = Sanitize(parameter.Name);
            string candidate = baseName;
            int suffix = 2;

            while (!reserved.Add(candidate))
            {
                candidate = $"{baseName}{suffix++}";
            }

            names.Add(candidate);
        }

        return names;
    }

    private static string Sanitize(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "T";
        }

        return LuaKeywords.IsStatementKeyword(name) || LuaKeywords.IsReservedTypeName(name)
            ? $"__{name}__"
            : name;
    }
}
