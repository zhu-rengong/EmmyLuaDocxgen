namespace Example.Core;

/// <summary>
/// Delegate with an optional parameter, mapped to <c>fun(entity: Example.Core.IEntity, minLevel?: integer): boolean</c>.
/// </summary>
public delegate bool EntityFilter(IEntity entity, int minLevel = 1);
