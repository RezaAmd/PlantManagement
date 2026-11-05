namespace Care.Domain;

/// <summary>
/// تخصیص یک برنامه مراقبت به یک نمونه گیاه.
/// </summary>
public class PlantCareAssignmentEntity : BaseEntity
{
    public Guid PlantId { get; set; }
    public Guid CarePlanId { get; set; }
    public DateOnly AssignedOn { get; set; }
    public DateOnly? EndedOn { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public CarePlanEntity CarePlan { get; set; } = null!;
    public ICollection<CareTaskExecutionEntity> Executions { get; set; } = new List<CareTaskExecutionEntity>();
}
