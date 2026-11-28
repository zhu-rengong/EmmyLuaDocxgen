using Example.Core;

namespace Example.Battle;

/// <summary>
/// Container type covering indexers, generic collection properties, variadic constructors and delegate parameters.
/// </summary>
public class BattleField
{
    private readonly List<BattleEntity> _entities = [];
    private int _turn;

    public BattleField(string name, params BattleEntity[] entities)
    {
        Name = name;
        _entities.AddRange(entities);
    }

    public BattleField()
        : this("Untitled")
    {
    }

    public string Name { get; }

    public int Turn => _turn;

    public int Count => _entities.Count;

    public bool IsOver { get; private set; }

    public Dictionary<string, int> Scores { get; } = [];

    public IEnumerable<BattleEntity> AliveEntities => _entities.Where(e => e.IsAlive);

    public Func<Func<int>[]>? HandlerFactory { get; set; }

    public Func<int?[]>? ResistanceFactory { get; set; }

    public Func<List<int>[]>? GroupFactory { get; set; }

    public BattleEntity this[int index] => _entities[index];

    public BattleEntity? this[string name] => _entities.FirstOrDefault(e => e.Name == name);

    public void Add(BattleEntity entity) => _entities.Add(entity);

    public void Each(BattleEventHandler handler)
    {
        foreach (var entity in _entities)
        {
            handler(entity, DamageType.Physical, 1);
        }
    }

    public BattleEntity? Find(EntityFilter filter) => _entities.FirstOrDefault(e => filter(e));

    public bool TryTake(string name, out BattleEntity? entity)
    {
        entity = this[name];
        return entity != null;
    }

    public void Divide(int value, out int quotient, out int remainder)
    {
        quotient = value / 2;
        remainder = value - (quotient * 2);
    }

    public void NextTurn() => _turn++;

    public void EndBattle() => IsOver = true;
}
