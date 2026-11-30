namespace Example.Enums;

/// <summary>
/// Signed values including a negative member: members are sorted by their unsigned representation.
/// </summary>
public enum Priority
{
    Low = -1,
    Normal = 0,
    High = 1,
    Critical = 2,
}

/// <summary>
/// Byte backed flags enum: the underlying type drives the ordering, the values stay plain integers.
/// </summary>
[Flags]
public enum SignalFlags : byte
{
    None = 0,
    Ready = 1,
    Busy = 2,
    Dead = 4,
}

/// <summary>
/// Duplicate values are legal aliases in C# and are emitted as separate members.
/// </summary>
public enum AliasCode
{
    None = 0,
    Default = 0,
    Unknown = 99,
}

/// <summary>
/// Long backed enum: values keep their full 64-bit range, including members beyond <c>int.MaxValue</c>.
/// </summary>
public enum BigId : long
{
    First = 1,
    Second = 2,
    Max = int.MaxValue,
    BeyondInt32 = (long)int.MaxValue + 1,
    Min = long.MinValue,
}

/// <summary>
/// Empty enum: emitted as a bare <c>CS.Example.Enums.EmptyKind = {}</c> table.
/// </summary>
public enum EmptyKind
{
}

/// <summary>
/// Container for a nested enum, emitted as <c>Example.Enums.KindContainer.NestedKind</c>.
/// </summary>
public class KindContainer
{
    public NestedKind Kind { get; set; } = NestedKind.Alpha;

    public enum NestedKind
    {
        Alpha = 0,
        Beta = 1,
    }
}
