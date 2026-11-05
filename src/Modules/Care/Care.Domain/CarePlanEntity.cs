namespace Care.Domain;

/// <summary>
/// الگوی برنامه مراقبت قابل تخصیص به یک یا چند گیاه.
/// </summary>
public class CarePlanEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CarePlanTaskEntity> Tasks { get; set; } = new List<CarePlanTaskEntity>();
    public ICollection<PlantCareAssignmentEntity> Assignments { get; set; } = new List<PlantCareAssignmentEntity>();
}
