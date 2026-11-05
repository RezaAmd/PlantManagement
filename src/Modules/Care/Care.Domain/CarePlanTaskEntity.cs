namespace Care.Domain;

/// <summary>
/// اتصال یک فعالیت به برنامه مراقبت، همراه با ترتیب و تناوب پیشنهادی.
/// </summary>
public class CarePlanTaskEntity : BaseEntity
{
    public Guid CarePlanId { get; set; }
    public Guid CareTaskId { get; set; }
    public int SortOrder { get; set; }
    public int? IntervalDays { get; set; }
    public string? Instructions { get; set; }

    public CarePlanEntity CarePlan { get; set; } = null!;
    public CareTaskEntity CareTask { get; set; } = null!;
}
