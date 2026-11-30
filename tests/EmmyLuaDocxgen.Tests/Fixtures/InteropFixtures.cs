using System.Collections;

namespace EmmyLuaDocxgen.Tests;

public sealed class RefOutSamples
{
    public void Increment(ref int value)
    {
        value++;
    }

    public bool TryGet(string key, out int value)
    {
        value = key.Length;

        return true;
    }

    public void Split(int value, out int quotient, out int remainder)
    {
        quotient = value / 2;
        remainder = value % 2;
    }

    public int Calculate(int x, ref int y, out string message)
    {
        message = "ok";
        y = x + y;

        return x;
    }

    public int Plain(int value) => value;

    public void Nothing()
    {
    }

    public int Sum(params int[] values) => values.Length;

    public int Optional(int value, int scale = 2) => value * scale;

    public T Identity<T>(T value) => value;
}

public sealed class IndexerSamples : IEnumerable
{
    public int this[string key] => key.Length;

    public int this[int index] => index;

    public int Count => 0;

    public IEnumerator GetEnumerator() => Array.Empty<int>().GetEnumerator();
}

public sealed class OperatorSamples
{
    public int Value { get; init; }

    public static OperatorSamples operator +(OperatorSamples left, OperatorSamples right) =>
        new() { Value = left.Value + right.Value };

    public static OperatorSamples operator -(OperatorSamples left, OperatorSamples right) =>
        new() { Value = left.Value - right.Value };

    public static OperatorSamples operator -(OperatorSamples value) => new() { Value = -value.Value };

    public static OperatorSamples operator *(OperatorSamples left, int scale) =>
        new() { Value = left.Value * scale };

    public static explicit operator int(OperatorSamples value) => value.Value;
}

public sealed class OddOperatorSamples
{
    public static OddOperatorSamples operator +(int delta, OddOperatorSamples right) => right;
}

public class VisibilitySamples
{
    public int Exposed { get; set; }

    internal int InternalValue { get; set; }

    protected int ProtectedValue { get; set; }

    private int PrivateValue { get; set; }

    public void Touch()
    {
        InternalValue++;
        ProtectedValue++;
        PrivateValue++;
    }
}
