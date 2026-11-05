namespace Plant.Domain;

/// <summary>
/// نمونه فیزیکی و مستقل یک گیاه در مجموعه.
/// </summary>
public class PlantEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public Guid? PlantCultivarId { get; set; }
    public Guid? CurrentLocationId { get; set; }
    public string PlantCode { get; set; } = null!;
    public DateOnly? AcquiredOn { get; set; }
    public DateOnly? PlantedOn { get; set; }
    public PlantStatus Status { get; set; } = PlantStatus.Active;
    public string? Notes { get; set; }

    public ICollection<PlantMediaEntity> Media { get; set; } = new List<PlantMediaEntity>();
    public ICollection<PlantLocationHistoryEntity> LocationHistory { get; set; } = new List<PlantLocationHistoryEntity>();
    public ICollection<PlantStatusHistoryEntity> StatusHistory { get; set; } = new List<PlantStatusHistoryEntity>();
}
