namespace Facility.Domain;

/// <summary>
/// محدوده پرورش در یک مجموعه؛ می‌تواند به گلخانه مشخصی متصل باشد.
/// </summary>
public class GrowingAreaEntity : BaseEntity
{
    public Guid FacilityId { get; set; }
    public Guid? GreenhouseId { get; set; }
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public string? Description { get; set; }

    public FacilityEntity Facility { get; set; } = null!;
    public GreenhouseEntity? Greenhouse { get; set; }
    public ICollection<PlantLocationEntity> Locations { get; set; } = new List<PlantLocationEntity>();
}
