namespace Example.Mapping;

/// <summary>
/// Generic collection shapes: every closed generic type is mapped to a composite <c>userdata</c> union.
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
