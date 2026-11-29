using Example.Core;

namespace Example.Mapping;

/// <summary>
/// Generic methods: class, reference type and struct constrained declarations are supported, interface constrained
/// and unconstrained declarations are ignored by the generator.
/// </summary>
public class GenericSamples
{
    public T Echo<T>(T value) where T : class => value;

    public T Pick<T>() where T : Entity, new() => new();

    public TOut Convert<TIn, TOut>(TIn input, TOut fallback)
        where TIn : class
        where TOut : class => fallback;

    /// <summary>
    /// Negative case: an interface constraint is rejected by <c>IsSupportedGenericMethod</c>.
    /// </summary>
    public T InterfaceBound<T>(T value) where T : IEntity => value;

    /// <summary>
    /// Struct constraint: <c>System.ValueType</c> is a class, so the method is supported and the constraint becomes
    /// <c>---@generic T : System.ValueType</c>.
    /// </summary>
    public T StructBound<T>(T value) where T : struct => value;

    /// <summary>
    /// Negative case: an unconstrained generic method is rejected by <c>IsSupportedGenericMethod</c>.
    /// </summary>
    public T Unbound<T>(T value) => value;
}
