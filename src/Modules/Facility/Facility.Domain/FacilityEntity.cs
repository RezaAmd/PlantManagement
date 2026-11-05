namespace Facility.Domain;

/// <summary>
/// مجموعه یا محل اصلی نگهداری گیاهان.
/// </summary>
public class FacilityEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string? Description { get; set; }

    public ICollection<GreenhouseEntity> Greenhouses { get; set; } = new List<GreenhouseEntity>();
    public ICollection<GrowingAreaEntity> GrowingAreas { get; set; } = new List<GrowingAreaEntity>();
}
