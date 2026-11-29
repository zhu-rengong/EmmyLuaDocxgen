namespace Example.Mapping;

/// <summary>
/// External CLR types without a Lua mapping stay as fully qualified names.
/// </summary>
public class ExternalTypeSamples
{
    public DateTime CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public TimeSpan Duration { get; set; }

    public Guid Id { get; set; }

    public Uri? Location { get; set; }

    public Version ApiVersion { get; } = new(1, 0);
}
