namespace Example.Core;

/// <summary>
/// Minimal entity contract, used to demonstrate interface inheritance in the generated docs.
/// </summary>
public interface IEntity
{
    int Id { get; }

    string Name { get; }

    bool IsAlive { get; }

    int TakeDamage(int amount);
}
