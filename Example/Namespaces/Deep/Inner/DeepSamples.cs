namespace Example.Namespaces.Deep.Inner;

public enum DeepKind
{
    Alpha = 0,
    Beta = 1,
}

public delegate void DeepHandler(DeepKind kind);

/// <summary>
/// Three level deep namespace, emitted under <c>Example/Namespaces/Deep/Inner.lua</c>.
/// </summary>
public class DeepType
{
    public DeepHandler? Handler { get; set; }

    public DeepKind Kind { get; set; }

    public string Path => "Example.Namespaces.Deep.Inner";
}
