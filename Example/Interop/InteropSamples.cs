using System.Collections;

namespace Example.Interop;

/// <summary>
/// Reference and output parameters are unpacked into multiple return values by the runtime.
/// </summary>
public class InteropSamples
{
    /// <summary>
    /// Accumulates into <paramref name="total"/> and returns the new value.
    /// </summary>
    /// <param name="total">Running total.</param>
    /// <param name="delta">Amount to add.</param>
    /// <returns>The updated total.</returns>
    public int Accumulate(ref int total, int delta)
    {
        total += delta;

        return total;
    }

    /// <summary>
    /// Writes the value through an out parameter.
    /// </summary>
    public bool TryPeek(string key, out string value)
    {
        value = key;

        return key.Length > 0;
    }

    /// <summary>
    /// Splits a number into quotient and remainder without a return value.
    /// </summary>
    public void Split(int value, out int quotient, out int remainder)
    {
        quotient = value / 2;
        remainder = value % 2;
    }

    /// <summary>
    /// Reference-only parameter is both input and output.
    /// </summary>
    public void Bump(ref int value)
    {
        value++;
    }

    /// <summary>
    /// Plain method returning a single value.
    /// </summary>
    public int Double(int value) => value * 2;

    /// <summary>
    /// Returns nothing at all.
    /// </summary>
    public void Noop()
    {
    }

    /// <summary>
    /// Accepts any number of trailing values.
    /// </summary>
    public int Count(params string[] values) => values.Length;

    /// <summary>
    /// Optional parameters are detected through the default value.
    /// </summary>
    public double Scale(double value, double factor = 2.0) => value * factor;

    /// <summary>
    /// Generic method receives its type argument before the declared parameters.
    /// </summary>
    public T Echo<T>(T value) => value;

    public event EventHandler? Changed;

    /// <summary>
    /// Value-typed event handlers are rejected by the runtime, so this event never reaches Lua.
    /// </summary>
    public event Action<int>? Ticked;

    public event Func<int>? Polled;

    public void Raise()
    {
        Changed?.Invoke(this, EventArgs.Empty);
        Ticked?.Invoke(0);
        Polled?.Invoke();
    }
}

/// <summary>
/// Indexers keyed by strings are unreachable from Lua, non-string keys are reachable.
/// </summary>
public class IndexedSamples : IEnumerable
{
    private readonly Dictionary<int, string> _names = [];

    private readonly Dictionary<string, string> _labels = [];

    public string this[int index]
    {
        get => _names.TryGetValue(index, out string? value) ? value : string.Empty;
        set => _names[index] = value;
    }

    public string this[string label]
    {
        get => _labels.TryGetValue(label, out string? value) ? value : string.Empty;
        set => _labels[label] = value;
    }

    /// <summary>
    /// Backing entry count, drives the length operator.
    /// </summary>
    public int Count => _names.Count;

    public IEnumerator GetEnumerator() => _names.Values.GetEnumerator();
}

/// <summary>
/// Only operators actually dispatched by the runtime are annotated.
/// </summary>
public readonly struct Vector : IComparable<Vector>
{
    public Vector(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; }

    public double Y { get; }

    public static Vector operator +(Vector left, Vector right) => new(left.X + right.X, left.Y + right.Y);

    public static Vector operator -(Vector left, Vector right) => new(left.X - right.X, left.Y - right.Y);

    public static Vector operator -(Vector value) => new(-value.X, -value.Y);

    public static Vector operator *(Vector left, double scale) => new(left.X * scale, left.Y * scale);

    public static Vector operator %(Vector left, double scale) => new(left.X % scale, left.Y % scale);

    public static Vector operator ^(Vector left, double exponent) => new(Math.Pow(left.X, exponent), Math.Pow(left.Y, exponent));

    public int CompareTo(Vector other) => (X * X + Y * Y).CompareTo(other.X * other.X + other.Y * other.Y);
}

/// <summary>
/// Nested types become static members on the declaring type.
/// </summary>
public static class Registry
{
    public const string Version = "1.0.0";

    public static int Count { get; private set; }

    public static void Track() => Count++;

    public sealed class Entry
    {
        public string Name { get; set; } = string.Empty;
    }
}
