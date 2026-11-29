namespace Example.Core;

/// <summary>
/// Declares a type in the <c>Example.Core</c> namespace from the second assembly: the namespace is shared with the
/// first assembly while the type name stays unique, so both assemblies contribute to the same <c>CS.Example.Core</c> table.
/// </summary>
public sealed class SharedMarker
{
    public SharedMarker(string label)
    {
        Label = label;
    }

    public string Label { get; }

    public int Weight { get; init; }
}
