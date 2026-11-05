namespace Care.Domain;

/// <summary>
/// مشاهده وضعیت واقعی گیاه؛ مانند تغییر برگ، لکه، رشد جدید یا علائم تنش.
/// </summary>
public class PlantObservationEntity : BaseEntity
{
    public Guid PlantId { get; set; }
    public DateTimeOffset ObservedAt { get; set; } = DateTimeOffset.UtcNow;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ObservationSeverity Severity { get; set; } = ObservationSeverity.Unknown;
    public string? SuspectedCause { get; set; }
    public string? ActionTaken { get; set; }
}
