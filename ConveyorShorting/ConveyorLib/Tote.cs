namespace LoadShorting;

/// <summary>
/// A tote containing products grouped by SKU.
/// </summary>
public class Tote : Load
{
    public int SkuCount { get; set; }

    public override string TypeName => nameof(Tote);
}
