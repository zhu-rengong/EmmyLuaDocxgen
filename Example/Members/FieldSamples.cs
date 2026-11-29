namespace Example.Members;

public enum FieldKind
{
    None,
    Fire,
}

public delegate void FieldHandler();

/// <summary>
/// Field shapes: const, static readonly, enum typed, delegate typed and every visibility.
/// </summary>
public class FieldSamples
{
    public const int MaxSlots = 8;

    public const string Prefix = "slot:";

    public static readonly FieldSamples Empty = new();

    public FieldKind Kind;

    public FieldHandler? Handler;

    protected int Capacity;

    internal string Tag = FieldKind.None.ToString();

    private int _used;

    public int Used => _used;

    public void Fill()
    {
        _used = Math.Min(Capacity, MaxSlots);
        Capacity = _used;
    }
}
