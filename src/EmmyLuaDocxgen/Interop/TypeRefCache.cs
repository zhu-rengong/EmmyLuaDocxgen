using System.Diagnostics.CodeAnalysis;
using EmmyLuaDocxgen.Model;

namespace EmmyLuaDocxgen.Interop;

internal sealed class TypeRefCache
{
    private readonly Dictionary<Type, LuaTypeRef> _map = [];
    private readonly HashSet<Type> _inProgress = [];

    public bool TryGet(Type type, [NotNullWhen(true)] out LuaTypeRef? value) => _map.TryGetValue(type, out value);

    public void Set(Type type, LuaTypeRef value) => _map[type] = value;

    public bool Enter(Type type) => _inProgress.Add(type);

    public void Leave(Type type) => _inProgress.Remove(type);

    public bool IsInProgress(Type type) => _inProgress.Contains(type);
}
