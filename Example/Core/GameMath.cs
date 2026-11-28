namespace Example.Core;

/// <summary>
/// Static class demonstrating constant fields, method overloads, optional parameters and variadic parameters.
/// </summary>
public static class GameMath
{
    public const int MaxLevel = 99;

    public static int Clamp(int value, int min, int max) => Math.Clamp(value, min, max);

    public static float Clamp(float value, float min, float max) => Math.Clamp(value, min, max);

    public static float Lerp(float from, float to, float t = 0.5f) => from + ((to - from) * t);

    public static int Sum(params int[] values) => values.Sum();

    public static bool Any(IEnumerable<IEntity> entities, EntityFilter filter) => entities.Any(e => filter(e));
}
