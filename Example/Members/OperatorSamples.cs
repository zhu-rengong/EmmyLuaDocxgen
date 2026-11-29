namespace Example.Members;

/// <summary>
/// Operators declared on a reference type: binary add/sub and unary negation.
/// </summary>
public class OperatorSamples
{
    public OperatorSamples(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static OperatorSamples operator +(OperatorSamples left, OperatorSamples right) => new(left.Value + right.Value);

    public static OperatorSamples operator -(OperatorSamples left, OperatorSamples right) => new(left.Value - right.Value);

    public static OperatorSamples operator -(OperatorSamples value) => new(-value.Value);
}

/// <summary>
/// Operators declared on a value type: all four binary operators supported by the generator.
/// </summary>
public readonly struct Meter
{
    public Meter(double value)
    {
        Value = value;
    }

    public double Value { get; }

    public static Meter operator +(Meter left, Meter right) => new(left.Value + right.Value);

    public static Meter operator -(Meter left, Meter right) => new(left.Value - right.Value);

    public static Meter operator *(Meter left, double scale) => new(left.Value * scale);

    public static Meter operator /(Meter left, double divisor) => new(left.Value / divisor);
}

/// <summary>
/// Negative case: the first operand is <c>int</c> instead of the declaring type, so the operator is skipped.
/// </summary>
public class OddAdder
{
    public OddAdder(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static OddAdder operator +(int value, OddAdder other) => new(value + other.Value);
}
