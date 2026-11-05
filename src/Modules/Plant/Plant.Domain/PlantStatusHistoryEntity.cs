namespace Plant.Domain;

/// <summary>
/// تاریخچه تغییر وضعیت نمونه گیاه.
/// </summary>
public class PlantStatusHistoryEntity : BaseEntity
{
    public Guid PlantId { get; set; }
    public PlantStatus PreviousStatus { get; set; }
    public PlantStatus NewStatus { get; set; }
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Reason { get; set; }

    public PlantEntity Plant { get; set; } = null!;
}
