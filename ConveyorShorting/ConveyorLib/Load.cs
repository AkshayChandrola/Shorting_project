namespace LoadShorting;

/// <summary>
/// Shared information for a tote or carton moving through the conveyor.
/// </summary>
public abstract class Load
{
    public int Id { get; set; }

    public int ItemCount { get; set; }

    public abstract string TypeName { get; }
}
