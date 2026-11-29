namespace Example.Second;

public enum ToolKind
{
    Hand = 0,
    Drill = 1,
}

/// <summary>
/// Second assembly type: overloaded constructors, a variadic parameter, an enum array and a static factory.
/// </summary>
public class Toolbox
{
    public Toolbox()
        : this("untitled")
    {
    }

    public Toolbox(string name, params ToolKind[] tools)
    {
        Name = name;
        Tools = tools;
    }

    public string Name { get; }

    public ToolKind[] Tools { get; }

    public ToolKind Current { get; set; }

    public void Select(ToolKind tool) => Current = tool;

    public static Toolbox CreateDefault() => new();
}
