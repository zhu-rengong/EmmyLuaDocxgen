using Example.Enums;

namespace Example.Members;

/// <summary>
/// Indexer shapes: integer key with a setter, string key read-only, enum key and a multidimensional negative case.
/// </summary>
public class IndexerSamples
{
    private readonly List<string> _values = [];

    private readonly Dictionary<Priority, string> _byPriority = [];

    public string this[int index]
    {
        get => _values[index];
        set => _values[index] = value;
    }

    public string? this[string key] => _values.FirstOrDefault(value => value == key);

    public string this[Priority priority]
    {
        get => _byPriority[priority];
        set => _byPriority[priority] = value;
    }

    /// <summary>
    /// Negative case: multidimensional indexers are ignored because only one index parameter is supported.
    /// </summary>
    public string this[int row, int column] => $"{row},{column}";
}
