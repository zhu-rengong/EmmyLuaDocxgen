namespace Example.Members;

/// <summary>
/// Abstract and virtual properties declared on a base type.
/// </summary>
public abstract class PropertyBase
{
    public abstract string Label { get; }

    public virtual int Weight => 1;
}

/// <summary>
/// Property shapes: auto, get-only, private setter, static, init, computed, virtual and override.
/// </summary>
public class PropertySamples : PropertyBase
{
    public PropertySamples(string name)
    {
        ReadOnlyName = name;
        Tag = name;
    }

    public string Name { get; set; } = "sample";

    public string ReadOnlyName { get; }

    public int Count { get; private set; }

    public static int Shared { get; set; }

    public string Tag { get; init; }

    public override string Label => Name.ToUpperInvariant();

    public override int Weight => base.Weight + Count;

    public int Doubled => Count * 2;

    public void Increment() => Count++;
}
