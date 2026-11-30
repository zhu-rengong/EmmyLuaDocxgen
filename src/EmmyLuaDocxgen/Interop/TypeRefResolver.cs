using System.Reflection;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class TypeRefResolver(TypeRefCache cache, ReferencedTypeCollector referenced)
{
    public const string VoidTypeName = "System.Void";
    public const string TaskTypeName = "System.Threading.Tasks.Task";
    public const string ValueTaskTypeName = "System.Threading.Tasks.ValueTask";
    public const string DelegateTypeName = "System.Delegate";
    public const string NullableTypeName = "System.Nullable`1";

    private readonly Dictionary<Type, LuaTypeRef> _local = [];

    public static bool IsVoid(Type type) => type.FullName == VoidTypeName;

    public static bool IsDelegate(Type type) => IsAssignableTo(type, DelegateTypeName);

    public static bool IsAsyncReturn(Type type) =>
        IsAssignableTo(type, TaskTypeName) || GetDefinitionFullName(type) == ValueTaskTypeName;

    public static bool IsAsyncMethod(MethodInfo method) =>
        IsAsyncReturn(method.ReturnType)
        || RuntimeAttributes.HasAttribute(method, RuntimeAttributes.AsyncStateMachine);

    public static bool IsNullable(Type type, out Type underlying)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition().FullName == NullableTypeName)
        {
            underlying = type.GetGenericArguments()[0];

            return true;
        }

        underlying = type;

        return false;
    }

    public static bool IsAssignableTo(Type type, string baseTypeFullName)
    {
        for (Type? current = type; current is not null; current = current.BaseType)
        {
            if (current.FullName == baseTypeFullName)
            {
                return true;
            }
        }

        return false;
    }

    public static string? GetDefinitionFullName(Type type)
    {
        if (!type.IsGenericType)
        {
            return type.FullName;
        }

        string? definition = type.GetGenericTypeDefinition().FullName;

        if (definition is null)
        {
            return null;
        }

        int arityIndex = definition.LastIndexOf('`');

        return arityIndex < 0 ? definition : definition[..arityIndex];
    }

    public LuaTypeRef Resolve(Type type)
    {
        if (_local.TryGetValue(type, out LuaTypeRef? local))
        {
            return local;
        }

        if (cache.TryGet(type, out LuaTypeRef? cached))
        {
            return cached;
        }

        if (type.IsGenericParameter || type.IsByRef || type.IsArray || type.IsGenericType)
        {
            if (!cache.Enter(type))
            {
                return new NamedTypeRef(type.Name);
            }
        }

        LuaTypeRef result = ResolveCore(type);
        _local[type] = result;
        cache.Leave(type);

        return result;
    }

    public LuaTypeRef? TryResolveReturn(Type type) => IsVoid(type) ? null : Resolve(type);

    private LuaTypeRef ResolveCore(Type type)
    {
        if (type.IsByRef)
        {
            return Resolve(type.GetElementType()!);
        }

        if (type.IsGenericParameter)
        {
            return new NamedTypeRef(type.Name);
        }

        if (type.IsPointer || type.IsFunctionPointer)
        {
            return LuaTypeRef.Userdata;
        }

        if (IsNullable(type, out Type underlying))
        {
            return new UnionTypeRef([Resolve(underlying), LuaTypeRef.Nil]);
        }

        if (type.IsArray)
        {
            return new ArrayTypeRef(Resolve(type.GetElementType()!));
        }

        if (IsDelegate(type))
        {
            return ResolveDelegate(type);
        }

        return RegisterNamed(type);
    }

    private LuaTypeRef ResolveDelegate(Type type)
    {
        MethodInfo? invoke = type.GetMethod("Invoke");

        if (invoke is null)
        {
            return new FunctionTypeRef([], []);
        }

        List<ParameterModel> parameters = [];

        foreach (ParameterInfo parameter in invoke.GetParameters())
        {
            if (RuntimeAttributes.HasAttribute(parameter, RuntimeAttributes.ParamArray))
            {
                parameters.Add(new ParameterModel(
                    ParameterModel.VariadicName,
                    Resolve(parameter.ParameterType.GetElementType()!),
                    false,
                    true));

                continue;
            }

            parameters.Add(new ParameterModel(
                parameter.Name ?? "arg",
                Resolve(parameter.ParameterType),
                parameter.IsOptional,
                false));
        }

        LuaTypeRef? returnType = TryResolveReturn(invoke.ReturnType);

        return new FunctionTypeRef(parameters, returnType is null ? [] : [returnType]);
    }

    private LuaTypeRef RegisterNamed(Type type)
    {
        string name = TypeIdentity.GetDocumentName(type);

        if (!type.IsGenericType)
        {
            referenced.Register(name, []);

            return new NamedTypeRef(name);
        }

        Type definition = type.IsGenericTypeDefinition ? type : type.GetGenericTypeDefinition();
        Type[] definitionArguments = definition.GetGenericArguments();
        Type[] arguments = type.GetGenericArguments();
        List<LuaTypeRef> resolved = [];
        List<string> names = [];
        HashSet<string> seen = new(StringComparer.Ordinal);

        for (int index = 0; index < arguments.Length; index++)
        {
            resolved.Add(Resolve(arguments[index]));
            names.Add(AllocateName(definitionArguments[index].Name, seen));
        }

        referenced.Register(name, names);

        return new GenericTypeRef(name, resolved);
    }

    private static string AllocateName(string baseName, HashSet<string> seen)
    {
        string name = string.IsNullOrWhiteSpace(baseName) ? "T" : baseName;

        if (seen.Add(name))
        {
            return name;
        }

        int suffix = 2;

        while (!seen.Add($"{name}{suffix}"))
        {
            suffix++;
        }

        return $"{name}{suffix}";
    }
}
