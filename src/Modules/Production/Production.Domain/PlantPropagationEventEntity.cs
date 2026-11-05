namespace Production.Domain;

/// <summary>
/// یک رویداد تکثیر که می‌تواند چند والد و چند خروجی داشته باشد.
/// </summary>
public class PlantPropagationEventEntity : BaseEntity
{
    public Guid PropagationMethodId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public PropagationEventStatus Status { get; set; } = PropagationEventStatus.InProgress;
    public string? Description { get; set; }
    public string? Notes { get; set; }

    public ICollection<PlantPropagationParentEntity> Parents { get; set; } = new List<PlantPropagationParentEntity>();
    public ICollection<PlantPropagationOutputEntity> Outputs { get; set; } = new List<PlantPropagationOutputEntity>();
}
