namespace Facility.Domain;

/// <summary>
/// موقعیت قابل انتخاب برای استقرار گیاه؛ مانند قفسه، میز یا بخش مشخص.
/// </summary>
public class PlantLocationEntity : BaseEntity
{
    public Guid GrowingAreaId { get; set; }
    public Guid? ParentLocationId { get; set; }
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public string? Description { get; set; }

    public GrowingAreaEntity GrowingArea { get; set; } = null!;
    public PlantLocationEntity? ParentLocation { get; set; }
    public ICollection<PlantLocationEntity> Children { get; set; } = new List<PlantLocationEntity>();
}
