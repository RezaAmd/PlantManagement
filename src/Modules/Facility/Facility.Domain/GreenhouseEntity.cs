namespace Facility.Domain;

/// <summary>
/// گلخانه متعلق به یک مجموعه.
/// </summary>
public class GreenhouseEntity : BaseEntity
{
    public Guid FacilityId { get; set; }
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public string? Description { get; set; }

    public FacilityEntity Facility { get; set; } = null!;
    public ICollection<GrowingAreaEntity> GrowingAreas { get; set; } = new List<GrowingAreaEntity>();
}
