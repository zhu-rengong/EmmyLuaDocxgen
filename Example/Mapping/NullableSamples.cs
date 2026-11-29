using Example.Core;
using Example.Delegates;
using Example.Enums;

namespace Example.Mapping;

/// <summary>
/// <c>Nullable&lt;T&gt;</c> shapes: value type, enum, struct and external type. Reference nullability is an annotation,
/// so the delegate member stays a bare function type without <c>nil</c>.
/// </summary>
public class NullableSamples
{
    public int? Count { get; set; }

    public Priority? Priority { get; set; }

    public Vector2Int? Position { get; set; }

    public LevelFilter? Filter { get; set; }

    public DateTime? Timestamp { get; set; }
}
