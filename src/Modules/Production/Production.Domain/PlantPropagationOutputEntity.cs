namespace Production.Domain;

/// <summary>
/// یک نمونه گیاه ایجادشده به‌عنوان خروجی رویداد تکثیر.
/// </summary>
public class PlantPropagationOutputEntity : BaseEntity
{
    public Guid PropagationEventId { get; set; }
    public Guid PlantId { get; set; }
    public int? SequenceNumber { get; set; }
    public string? Notes { get; set; }

    public PlantPropagationEventEntity PropagationEvent { get; set; } = null!;
}
