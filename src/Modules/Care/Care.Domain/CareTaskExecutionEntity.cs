namespace Care.Domain;

/// <summary>
/// ثبت اجرای واقعی یک فعالیت مراقبتی برای گیاه.
/// </summary>
public class CareTaskExecutionEntity : BaseEntity
{
    public Guid PlantCareAssignmentId { get; set; }
    public Guid CareTaskId { get; set; }
    public DateTimeOffset ExecutedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Notes { get; set; }
    public decimal? Quantity { get; set; }
    public Guid? UnitOfMeasurementId { get; set; }

    public PlantCareAssignmentEntity PlantCareAssignment { get; set; } = null!;
    public CareTaskEntity CareTask { get; set; } = null!;
}
