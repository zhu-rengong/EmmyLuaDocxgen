namespace Example.Mapping;

/// <summary>
/// Named type with an indexer: since the type has a qualified name it is emitted as a reference, not as userdata.
/// </summary>
public class CustomCollection
{
    private readonly List<string> _items = [];

    public string this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public void Add(string value) => _items.Add(value);
}

/// <summary>
/// Nested generic collections: generic names appear as elements of arrays, dictionaries and other generic types.
/// </summary>
public class GenericHolder
{
    public object Payload { get; set; } = new();

    public List<List<int>> Matrix { get; } = [];

    public Dictionary<string, List<int>> Buckets { get; } = [];

    public CustomCollection Custom { get; } = new();
}
