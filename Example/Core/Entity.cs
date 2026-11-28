namespace Example.Core;

/// <summary>
/// Abstract base type covering access modifiers, keywords escaping, generic methods and nested types.
/// </summary>
public abstract class Entity : IEntity
{
    private int _health;
    protected int MaxHealth;
    internal string Tag = string.Empty;

    protected Entity(int id, string name, int maxHealth = 100)
    {
        Id = id;
        Name = name;
        MaxHealth = maxHealth;
        _health = maxHealth;
    }

    public int Id { get; }

    public string Name { get; protected set; }

    public bool IsAlive => _health > 0;

    public int Health => _health;

    public static int TotalCreated { get; private set; }

    public abstract string Archetype { get; }

    public abstract int TakeDamage(int amount);

    public virtual void Heal(int amount)
    {
        _health = Math.Min(_health + amount, MaxHealth);
    }

    protected void ResetHealth()
    {
        _health = MaxHealth;
        TotalCreated++;
    }

    /// <summary>
    /// Parameter names collide with Lua keywords and are escaped as <c>__in__</c> / <c>__end__</c>.
    /// </summary>
    public void SetTag(string @in, string end)
    {
        Tag = $"{@in}:{end}";
    }

    public bool Matches(EntityFilter filter) => filter(this);

    [Obsolete("Use SetTag instead.")]
    public void SetLabel(string @in, string end) => SetTag(@in, end);

    /// <summary>
    /// Generic method with a class constraint, emitted as <c>---@generic T : Example.Core.Entity</c>.
    /// </summary>
    public static T Create<T>() where T : Entity, new() => new();

    /// <summary>
    /// Nested type, referenced by the config as <c>Example.Core.Entity+Metadata</c>.
    /// </summary>
    public sealed class Metadata
    {
        public string Version { get; set; } = "1.0.0";

        public static Metadata Empty { get; } = new();
    }
}
