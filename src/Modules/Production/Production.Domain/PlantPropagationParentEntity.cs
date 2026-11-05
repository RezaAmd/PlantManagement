namespace Production.Domain;

/// <summary>
/// مشارکت یک نمونه گیاه به‌عنوان والد در رویداد تکثیر.
/// </summary>
public class PlantPropagationParentEntity : BaseEntity
{
    public Guid PropagationEventId { get; set; }
    public Guid ParentPlantId { get; set; }
    public Guid ParentRoleId { get; set; }
    public string? ContributionNotes { get; set; }

    public PlantPropagationEventEntity PropagationEvent { get; set; } = null!;
}
