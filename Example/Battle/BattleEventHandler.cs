namespace Example.Battle;

/// <summary>
/// Delegate referencing another documented type, mapped to a Lua function type.
/// </summary>
public delegate void BattleEventHandler(BattleEntity sender, DamageType type, int amount);
