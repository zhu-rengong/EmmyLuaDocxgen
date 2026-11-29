using Example.Delegates;

namespace Example.Mapping;

/// <summary>
/// Array shapes: single dimension, jagged, nullable element, delegate element and generic element.
/// </summary>
public class ArraySamples
{
    public int[] Values { get; } = [];

    public int[][] Grid { get; } = [];

    public int?[] OptionalValues { get; } = [];

    public string[][] Lines { get; } = [];

    public LevelFilter[] Filters { get; } = [];

    public List<int>[] Groups { get; } = [];
}
