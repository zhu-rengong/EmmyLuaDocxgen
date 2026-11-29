namespace Example.Members;

/// <summary>
/// Visibility shapes: private, protected and internal members are emitted with their annotation.
/// </summary>
public class VisibilitySamples
{
    private int _hidden;

    protected int Guarded;

    internal int Shared;

    public int Visible { get; set; }

    public int HiddenValue => _hidden;

    public void Touch()
    {
        Hidden();
        Shielded();
        Local();
    }

    private void Hidden() => _hidden++;

    protected void Shielded() => Guarded++;

    internal void Local() => Shared++;
}
