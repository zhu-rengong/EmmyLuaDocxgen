namespace Example.Mapping;

/// <summary>
/// Generic collection shapes: every generic type is emitted with its full generic name and type arguments.
/// </summary>
public class CollectionSamples
{
    public List<string> Names { get; } = [];

    public Dictionary<string, int> Scores { get; } = [];

    public HashSet<int> Ids { get; } = [];

    public Queue<string> Pending { get; } = new();

    public Stack<int> History { get; } = new();

    public IReadOnlyList<string> ReadOnlyNames { get; } = [];

    public IEnumerable<int> Sequence { get; } = [];

    public IEnumerator<int> Cursor { get; } = Enumerable.Empty<int>().GetEnumerator();

    public KeyValuePair<string, int> Pair { get; set; }

    public (int Id, string Name) Entry { get; set; }
}
