namespace Plant.Domain;

/// <summary>
/// سابقه انتقال نمونه گیاه بین موقعیت‌ها.
/// </summary>
public class PlantLocationHistoryEntity : BaseEntity
{
    public Guid PlantId { get; set; }
    public Guid? FromLocationId { get; set; }
    public Guid ToLocationId { get; set; }
    public DateTimeOffset MovedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Reason { get; set; }

    public PlantEntity Plant { get; set; } = null!;
}
