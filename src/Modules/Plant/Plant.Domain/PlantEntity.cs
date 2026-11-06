namespace Plant.Domain;

/// <summary>
/// نمونه فیزیکی و مستقل یک گیاه در مجموعه.
/// </summary>
public class PlantEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long CreatedAt { get; init; } = DateTimeOffset.Now.ToUnixTimeSeconds();
    public long? UpdatedAt { get; set; }
}
