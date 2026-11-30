using Example.Core;

namespace Example.Mapping;

/// <summary>
/// Generic methods: class, reference type, struct, interface and unconstrained declarations are supported.
/// </summary>
public class GenericSamples
{
    public T Echo<T>(T value) where T : class => value;

    public T Pick<T>() where T : Entity, new() => new();

    public TOut Convert<TIn, TOut>(TIn input, TOut fallback)
        where TIn : class
        where TOut : class => fallback;

    /// <summary>
    /// Interface constraint: emitted as <c>---@generic T : Example.Core.IEntity</c>.
    /// </summary>
    public T InterfaceBound<T>(T value) where T : IEntity => value;

    /// <summary>
    /// Struct constraint: <c>System.ValueType</c> is a class, so the constraint becomes
    /// <c>---@generic T : System.ValueType</c>.
    /// </summary>
    public T StructBound<T>(T value) where T : struct => value;

    /// <summary>
    /// Unconstrained generic method: emitted without a generic constraint.
    /// </summary>
    public T Unbound<T>(T value) => value;

    /// <summary>
    /// Parameter named like the synthesized leading generic argument: the generated signature renames it,
    /// so <c>generic0</c> stays the class type parameter placeholder.
    /// </summary>
    public T Collide<T>(int generic0) => default!;
}

/// <summary>
/// Generic type with instance members, static members and a constructor. The class type parameter is emitted on
/// the <c>---@class</c> tag; constructors and static members also receive it as a leading <c>generic0</c> argument.
/// </summary>
public class GenericContainer<T>
{
    public static T Default = default!;

    public GenericContainer(T value)
    {
        Value = value;
    }

    public T Value { get; }

    public T Unwrap() => Value;

    public TValue Echo<TValue>(TValue value) => value;

    public static GenericContainer<T> Create(T value) => new(value);

    public static int Count() => 1;

    public static T Choose<TValue>(TValue value, T fallback) => fallback;
}
