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
/// Generic delegate declaration: emitted as <c>---@alias Example.Delegates.GenericFactory&lt;T&gt; fun(): T</c>.
/// </summary>
public delegate T GenericFactory<T>();

/// <summary>
/// Generic delegate with two parameters; closed instantiations used as member types stay function types.
/// </summary>
public delegate TResult GenericConverter<in T, out TResult>(T value);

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

    public GenericConverter<int, string>? Converter { get; set; }

    public NestedCallback? Callback { get; set; }

    public delegate int NestedCallback(int value);
}
