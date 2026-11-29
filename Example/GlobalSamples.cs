public enum GlobalKind
{
    None = 0,
    Custom = 1,
}

public delegate void GlobalHandler(string message);

/// <summary>
/// Root namespace type: without a namespace it is written to <c>output/Example/-.lua</c>.
/// </summary>
public class GlobalEntity
{
    public string Name { get; set; } = string.Empty;

    public GlobalKind Kind { get; set; }

    public GlobalHandler? OnChanged { get; set; }

    public void Raise() => OnChanged?.Invoke(Name);
}
