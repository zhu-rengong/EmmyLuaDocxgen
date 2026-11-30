using System.Collections.Frozen;
using EmmyLuaDocxgen.Lua;

namespace EmmyLuaDocxgen.Generation;

internal sealed class ExternalTypeRegistry
{
    private readonly FrozenSet<string> _documentedTypeNames;
    private readonly Dictionary<(string Name, int Arity), LuaClassStub> _stubs = [];
    private readonly object _gate = new();

    public ExternalTypeRegistry(IEnumerable<string> documentedTypeNames)
    {
        _documentedTypeNames = documentedTypeNames.ToFrozenSet(StringComparer.Ordinal);
    }

    public void Register(string name, IReadOnlyList<string> genericParameters)
    {
        lock (_gate)
        {
            if (_documentedTypeNames.Contains(name))
            {
                return;
            }

            _stubs.TryAdd(
                (name, genericParameters.Count),
                new LuaClassStub
                {
                    Name = name,
                    GenericParameters = [.. genericParameters]
                });
        }
    }

    public IReadOnlyList<LuaClassStub> GetStubs()
    {
        lock (_gate)
        {
            return
            [
                .. _stubs.Values
                    .OrderBy(stub => stub.Name, StringComparer.Ordinal)
                    .ThenBy(stub => stub.GenericParameters.Count)
            ];
        }
    }
}
