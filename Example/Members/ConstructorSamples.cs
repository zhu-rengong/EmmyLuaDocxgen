namespace Example.Members;

/// <summary>
/// Constructor overloads: parameterless, single parameter and a variadic primary signature.
/// </summary>
public class ConstructorSamples
{
    public ConstructorSamples()
        : this(0, string.Empty)
    {
    }

    public ConstructorSamples(int id)
        : this(id, string.Empty)
    {
    }

    public ConstructorSamples(int id, string name, params string[] tags)
    {
        Id = id;
        Name = name;
        Tags = tags;
    }

    public int Id { get; }

    public string Name { get; }

    public string[] Tags { get; }
}

/// <summary>
/// Negative case: only a private constructor exists, so no <c>__new</c> is emitted.
/// </summary>
public class PrivateCtorOnly
{
    private PrivateCtorOnly()
    {
    }

    public static PrivateCtorOnly Instance { get; } = new();
}

/// <summary>
/// Negative case: only an internal constructor exists, so no <c>__new</c> is emitted.
/// </summary>
public class InternalCtorOnly
{
    internal InternalCtorOnly()
    {
    }

    public static InternalCtorOnly Create() => new();
}

/// <summary>
/// Negative case: only a protected constructor exists, so no <c>__new</c> is emitted.
/// </summary>
public class ProtectedCtorOnly
{
    protected ProtectedCtorOnly()
    {
    }

    public string Name => "protected";
}
