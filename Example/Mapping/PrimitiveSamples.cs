using System.Text;

namespace Example.Mapping;

/// <summary>
/// Every primitive CLR type mapped by the generator.
/// </summary>
public class PrimitiveSamples
{
    public bool Flag { get; set; }

    public sbyte SByteValue { get; set; }

    public short Int16Value { get; set; }

    public int Int32Value { get; set; }

    public long Int64Value { get; set; }

    public byte ByteValue { get; set; }

    public ushort UInt16Value { get; set; }

    public uint UInt32Value { get; set; }

    public ulong UInt64Value { get; set; }

    public float SingleValue { get; set; }

    public double DoubleValue { get; set; }

    public decimal DecimalValue { get; set; }

    public char CharValue { get; set; }

    public string Text { get; set; } = string.Empty;

    public StringBuilder Builder { get; } = new();

    public IntPtr Pointer { get; set; }

    public UIntPtr UnsignedPointer { get; set; }

    public object Payload { get; set; } = new();
}
