using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EmmyLuaDocxgen.Interop;

internal sealed record ProbedMember(
    string Name,
    string Kind,
    bool IsStatic,
    int ParameterCount,
    int ByRefParameterCount,
    bool IsGeneric);

internal sealed record ProbedType(
    string FullName,
    string DescriptorKind,
    IReadOnlyList<ProbedMember> Members,
    string? Failure);

internal sealed class RuntimeDescriptorProbe : IDisposable
{
    private const string MoonSharpAssemblyName = "MoonSharp.Interpreter";
    private const string UserDataTypeName = "MoonSharp.Interpreter.UserData";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly AssemblyLoadContext _context;
    private readonly MethodInfo _registerType;
    private readonly Type _descriptorType;

    private RuntimeDescriptorProbe(AssemblyLoadContext context, Assembly moonSharp)
    {
        _context = context;
        Assembly userData = moonSharp.GetType(UserDataTypeName, throwOnError: true)!.Assembly;
        Type userDataType = userData.GetType(UserDataTypeName, throwOnError: true)!;

        _registerType = userDataType
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(method => method.Name == "RegisterType"
                && method.GetParameters() is [{ ParameterType: Type first }, ..]
                && first.FullName == "System.Type");

        _descriptorType = moonSharp.GetType(
            "MoonSharp.Interpreter.Interop.StandardUserDataDescriptor",
            throwOnError: true)!;
    }

    public static RuntimeDescriptorProbe? TryCreate(string moonSharpPath, string assemblyPath)
    {
        if (!File.Exists(moonSharpPath))
        {
            return null;
        }

        AssemblyLoadContext context = new($"probe-{Guid.NewGuid():N}", isCollectible: true);
        string probeDirectory = Path.GetDirectoryName(Path.GetFullPath(assemblyPath))!;

        context.Resolving += (loadContext, name) =>
        {
            foreach (string candidate in new[]
                     {
                         Path.Combine(probeDirectory, $"{name.Name}.dll"),
                         Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), $"{name.Name}.dll")
                     })
            {
                if (File.Exists(candidate))
                {
                    return loadContext.LoadFromAssemblyPath(candidate);
                }
            }

            return null;
        };

        try
        {
            Assembly moonSharp = context.LoadFromAssemblyPath(Path.GetFullPath(moonSharpPath));

            return new RuntimeDescriptorProbe(context, moonSharp);
        }
        catch (Exception)
        {
            context.Unload();

            return null;
        }
    }

    public IReadOnlyDictionary<string, ProbedType> Probe(string assemblyPath, Func<Type, bool> filter)
    {
        Dictionary<string, ProbedType> results = new(StringComparer.Ordinal);
        Assembly assembly = _context.LoadFromAssemblyPath(Path.GetFullPath(assemblyPath));
        Type[] types;

        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            types = [.. exception.Types.OfType<Type>()];
        }

        foreach (Type type in types.Where(filter))
        {
            results[type.FullName ?? type.Name] = ProbeType(type);
        }

        return results;
    }

    public string Serialize(IReadOnlyDictionary<string, ProbedType> types) =>
        JsonSerializer.Serialize(types, JsonOptions);

    public void Dispose() => _context.Unload();

    private ProbedType ProbeType(Type type)
    {
        try
        {
            object? descriptor = _registerType.Invoke(null, [type, null, null]);

            if (descriptor is null)
            {
                return new ProbedType(type.FullName ?? type.Name, "null", [], "RegisterType returned null");
            }

            (IReadOnlyList<ProbedMember> members, string? failure) = ReadMembers(descriptor);

            return new ProbedType(type.FullName ?? type.Name, descriptor.GetType().Name, members, failure);
        }
        catch (Exception exception)
        {
            return new ProbedType(
                type.FullName ?? type.Name,
                "failed",
                [],
                exception.InnerException?.Message ?? exception.Message);
        }
    }

    private (IReadOnlyList<ProbedMember> Members, string? Failure) ReadMembers(object descriptor)
    {
        string? failure = null;

        if (descriptor.GetType().GetProperty("MemberNames")?.GetValue(descriptor) is not System.Collections.IEnumerable names)
        {
            return ([], "descriptor does not expose MemberNames");
        }

        MethodInfo? indexMethod = _descriptorType.GetMethod(
            "Index",
            BindingFlags.Public | BindingFlags.Instance,
            [typeof(object), typeof(object)]);

        List<ProbedMember> members = [];

        foreach (string name in names.OfType<string>().Order(StringComparer.Ordinal))
        {
            ProbedMember? member = ReadMember(descriptor, name, ref failure);

            if (member is not null)
            {
                members.Add(member);
            }
        }

        return (members, failure);
    }

    private ProbedMember? ReadMember(object descriptor, string name, ref string? failure)
    {
        try
        {
            if (_descriptorType.GetProperty("Members", BindingFlags.Public | BindingFlags.Instance)
                    ?.GetValue(descriptor) is not System.Collections.IDictionary table
                || table[name] is not { } member)
            {
                return null;
            }

            Type type = member.GetType();
            ParameterInfo[] parameters = (ParameterInfo[]?)type.GetProperty("Parameters")?.GetValue(member) ?? [];

            return new ProbedMember(
                name,
                type.Name,
                (bool?)type.GetProperty("IsStatic")?.GetValue(member) ?? false,
                parameters.Length,
                parameters.Count(parameter => parameter.ParameterType.IsByRef),
                (bool?)type.GetProperty("IsGenericMethod")?.GetValue(member) ?? false);
        }
        catch (Exception exception)
        {
            failure ??= $"{name}: {exception.Message}";

            return null;
        }
    }
}
