namespace Metadata.Domain;

/// <summary>
/// واحد اندازه‌گیری؛ مانند ml، cm، g یا °C.
/// </summary>
public class UnitOfMeasurementEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Symbol { get; set; } = null!;
    public string? Dimension { get; set; }
}
