using Example.Core;

namespace Example.Battle;

/// <summary>
/// Derived type covering overloads, optional/variadic parameters, async methods, nullable values,
/// arrays, generic collections, delegate members and multiple constructors.
/// </summary>
public class BattleEntity : Entity
{
    private int _shield;
    private int _level = 1;

    public BattleEntity()
        : this(0, "Unnamed")
    {
    }

    public BattleEntity(int id, string name)
        : base(id, name)
    {
    }

    protected BattleEntity(int id, string name, int maxHealth)
        : base(id, name, maxHealth)
    {
    }

    public override string Archetype => "Battle";

    public DamageType DamageType { get; set; } = DamageType.Physical;

    public DamageType? AttackElement { get; set; }

    public int? Armor { get; set; }

    public int[] Resistances { get; } = new int[5];

    public List<string> Traits { get; } = [];

    public EntityFilter? Filter { get; set; }

    public BattleEventHandler? OnHit;

    public int Shield => _shield;

    public int Level => _level;

    public override int TakeDamage(int amount)
    {
        var absorbed = Math.Min(_shield, amount);
        _shield -= absorbed;

        var remaining = amount - absorbed;
        if (remaining > 0)
        {
            Heal(-remaining);
        }

        return remaining;
    }

    public int Attack(BattleEntity target) => Attack(target, 1.0);

    public int Attack(BattleEntity target, double critMultiplier) =>
        target.TakeDamage(CalculateDamage(10, critMultiplier));

    public int Attack(BattleEntity target, double critMultiplier, DamageType type) =>
        target.TakeDamage(CalculateDamage(10, critMultiplier, type));

    public int CalculateDamage(int baseDamage, double critMultiplier = 1.5, DamageType type = DamageType.Physical)
    {
        var value = (int)(baseDamage * critMultiplier);
        return type == DamageType.Chaos ? value * 2 : value;
    }

    public void ApplyDamage(params int[] amounts)
    {
        foreach (var amount in amounts)
        {
            TakeDamage(amount);
        }
    }

    public void AddShield(int amount) => _shield += amount;

    public async Task<int> LoadAsync(string path)
    {
        await Task.Delay(1);
        return path.Length + _level;
    }

    public new bool Matches(EntityFilter filter) => filter(this);

    public void RaiseHit(DamageType type, int amount) => OnHit?.Invoke(this, type, amount);
}
