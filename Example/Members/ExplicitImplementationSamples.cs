using Example.Core;

namespace Example.Members;

/// <summary>
/// Explicit interface implementation: member names contain dots, so the generator wraps them as
/// <c>["Example.Core.IEntity.Id"]</c> style field names.
/// </summary>
public class ExplicitImplementationSamples : IEntity
{
    int IEntity.Id => 7;

    string IEntity.Name => "explicit";

    bool IEntity.IsAlive => true;

    int IEntity.TakeDamage(int amount) => amount;

    public int Damage(int amount) => ((IEntity)this).TakeDamage(amount);

    /// <summary>
    /// Same simple name as the explicit implementation but a different accessibility: the two methods stay
    /// separate declarations so the <c>@private</c> marker of the explicit implementation is preserved.
    /// </summary>
    public string TakeDamage(string reason) => reason;
}
