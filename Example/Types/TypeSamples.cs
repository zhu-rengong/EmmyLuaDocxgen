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
/// Generic base type: <c>Box&lt;int&gt;</c> is emitted as <c>Box&lt;integer&gt;</c>; inherited members come from the
/// generic base declaration instead of being copied into the derived type.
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
/// Generic type declaration: emitted as <c>---@class Example.Types.GenericBox&lt;T&gt;</c>.
/// </summary>
public class GenericBox<T>
{
    public T Value { get; set; } = default!;
}

/// <summary>
/// Generic interface inheritance: every interface is emitted with its type arguments.
/// </summary>
public interface IRepository<T>
{
    int Count { get; }

    void Add(T value);

    T Get(int index);
}

public interface IReadOnlyRepository<T> : IRepository<T>
{
    bool Contains(T value);
}

/// <summary>
/// Generic interface implementation plus a static factory whose class type parameters become leading arguments.
/// </summary>
public sealed class Repository<T> : IReadOnlyRepository<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Add(T value) => _items.Add(value);

    public T Get(int index) => _items[index];

    public bool Contains(T value) => _items.Contains(value);

    public static Repository<T> Empty() => new();
}

/// <summary>
/// Generic type with two parameters: fields, a constructor and a static factory.
/// </summary>
public sealed class Pair<TKey, TValue>
{
    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public TKey Key { get; }

    public TValue Value { get; }

    public Pair<TValue, TKey> Swap() => new(Value, Key);

    public static Pair<TKey, TValue> Create(TKey key, TValue value) => new(key, value);
}

/// <summary>
/// Generic struct: the class type parameter is emitted on the declaration, while struct constraints are not expressible.
/// </summary>
public struct GenericMeter<T>
    where T : struct
{
    public GenericMeter(T value)
    {
        Value = value;
    }

    public T Value { get; }

    public static GenericMeter<T> Of(T value) => new(value);
}

/// <summary>
/// Nested generic type: the enclosing type parameter and the nested type parameter are both emitted.
/// </summary>
public class NestedGenericOuter<TOuter>
{
    public class Inner<TInner>
    {
        public TOuter OuterValue = default!;

        public TInner InnerValue = default!;
    }
}
