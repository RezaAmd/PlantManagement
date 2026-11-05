namespace Care.Domain;

/// <summary>
/// تعریف قابل استفاده مجدد یک فعالیت مراقبتی.
/// </summary>
public class CareTaskEntity : BaseEntity
{
    public Guid CareTaskTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int? DefaultIntervalDays { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CarePlanTaskEntity> PlanTasks { get; set; } = new List<CarePlanTaskEntity>();
}
