using Example.Core;

namespace Example.Delegates;

/// <summary>
/// Void delegate: mapped to <c>fun(message: string)</c> without a return type.
/// </summary>
public delegate void NotifyHandler(string message);

/// <summary>
/// Value returning delegate with two parameters.
/// </summary>
public delegate int ScoreSelector(IEntity entity, int weight);

/// <summary>
/// Delegate with an optional parameter, emitted as <c>minLevel?: integer</c>.
/// </summary>
public delegate bool LevelFilter(IEntity entity, int minLevel = 1);

/// <summary>
/// Delegate with a variadic parameter, emitted as <c>...: integer</c>.
/// </summary>
public delegate void BatchHandler(params int[] values);

/// <summary>
/// Generic delegate: the delegate type itself is filtered out, but a closed instantiation used as a member type is
/// still mapped to a function type.
/// </summary>
public delegate T GenericFactory<T>();

/// <summary>
/// Holds delegate typed members, including a nested delegate declaration.
/// </summary>
public class DelegateHolder
{
    public NotifyHandler? OnNotify { get; set; }

    public ScoreSelector? Selector { get; set; }

    public LevelFilter? Filter { get; set; }

    public BatchHandler? Batch { get; set; }

    public GenericFactory<int>? Factory { get; set; }

    public NestedCallback? Callback { get; set; }

    public delegate int NestedCallback(int value);
}
