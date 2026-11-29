namespace Example.Types;

/// <summary>
/// Sealed type: only the declared members are emitted, without any <c>__new</c> overload beyond the public constructor.
/// </summary>
public sealed class SealedEnemy
{
    public SealedEnemy(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public int Bounty { get; set; }

    public void Flee()
    {
        Bounty = 0;
    }
}

/// <summary>
/// Abstract type: the protected constructor is skipped, so no <c>__new</c> is generated.
/// </summary>
public abstract class AbstractUnit
{
    protected AbstractUnit(int armor)
    {
        Armor = armor;
    }

    public int Armor { get; protected set; }

    public abstract string Role { get; }

    public abstract int Power();

    public virtual void Boost()
    {
        Armor++;
    }
}

/// <summary>
/// External base type: the base class is emitted as <c>System.Exception</c> while inherited members are not collected.
/// </summary>
public class LegacyException : Exception
{
    public LegacyException(string message)
        : base(message)
    {
    }

    public int Code { get; init; }
}

public interface IReadable
{
    string Read();
}

public interface IWritable
{
    void Write(string value);
}

/// <summary>
/// Interface inheritance: both base interfaces are listed after <c>---@class</c>.
/// </summary>
public interface IDuplex : IReadable, IWritable
{
    bool IsOpen { get; }
}

public sealed class DuplexStream : IDuplex
{
    public bool IsOpen { get; private set; }

    public string Read() => IsOpen ? "data" : string.Empty;

    public void Write(string value)
    {
        IsOpen = value.Length > 0;
    }
}

/// <summary>
/// No public constructor: a private constructor plus a static factory means no <c>__new</c> is emitted.
/// </summary>
public class NoPublicCtor
{
    private NoPublicCtor()
    {
    }

    public string Tag { get; } = "no-public-ctor";

    public static NoPublicCtor Create() => new();
}

/// <summary>
/// Generic base type: <c>Box&lt;int&gt;</c> is closed, so the base type becomes <c>userdata</c> and the inherited
/// members of <c>Box&lt;int&gt;</c> and <c>object</c> are collected into the derived type.
/// </summary>
public class Box<T>
{
    public Box(T value)
    {
        Value = value;
    }

    public T Value { get; }

    public T Unwrap() => Value;
}

public class IntBox : Box<int>
{
    public IntBox(int value)
        : base(value)
    {
    }

    public int Doubled => Value * 2;
}

/// <summary>
/// Static type: no constructor members, only fields and static methods.
/// </summary>
public static class UnitRegistry
{
    public const string DefaultName = "unit";

    public static int Count { get; private set; }

    public static void Register() => Count++;
}

/// <summary>
/// Negative case: generic types are removed by the loader, so this declaration never reaches the output.
/// </summary>
public class GenericBox<T>
{
    public T Value { get; set; } = default!;
}
