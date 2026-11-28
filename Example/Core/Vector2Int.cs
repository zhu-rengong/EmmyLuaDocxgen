namespace Example.Core;

/// <summary>
/// Value type demonstrating fields, a static readonly field, a computed property, constructors and operators.
/// </summary>
public struct Vector2Int
{
    public static readonly Vector2Int Zero = new(0, 0);

    public int X;
    public int Y;

    public Vector2Int(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int Length => Math.Abs(X) + Math.Abs(Y);

    public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new(a.X + b.X, a.Y + b.Y);

    public static Vector2Int operator -(Vector2Int a, Vector2Int b) => new(a.X - b.X, a.Y - b.Y);

    public static Vector2Int operator *(Vector2Int a, int scale) => new(a.X * scale, a.Y * scale);

    public static Vector2Int operator /(Vector2Int a, int divisor) => new(a.X / divisor, a.Y / divisor);

    public static Vector2Int operator -(Vector2Int a) => new(-a.X, -a.Y);
}
