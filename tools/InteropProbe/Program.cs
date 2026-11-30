using EmmyLuaDocxgen.Interop;

if (args.Length < 3)
{
    Console.Error.WriteLine("usage: InteropProbe <moonSharp.dll> <assembly.dll> <output.json> [typePrefix...]");

    return 1;
}

string moonSharpPath = args[0];
string assemblyPath = args[1];
string outputPath = args[2];
string[] prefixes = args.Length > 3 ? args[3..] : [string.Empty];

using RuntimeDescriptorProbe? probe = RuntimeDescriptorProbe.TryCreate(moonSharpPath, assemblyPath);

if (probe is null)
{
    Console.Error.WriteLine($"failed to load MoonSharp from '{moonSharpPath}'");

    return 2;
}

IReadOnlyDictionary<string, ProbedType> types = probe.Probe(
    assemblyPath,
    type => type.FullName is string name
        && prefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)));

File.WriteAllText(outputPath, probe.Serialize(types));

int failures = types.Values.Count(type => type.Failure is not null);

Console.WriteLine($"{types.Count} types, {types.Values.Sum(type => type.Members.Count)} members, {failures} failures");

return 0;
