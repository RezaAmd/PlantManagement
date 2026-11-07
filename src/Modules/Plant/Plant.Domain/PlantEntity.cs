namespace Plant.Domain;

/// <summary>
/// نمونه فیزیکی و مستقل یک گیاه در مجموعه.
/// </summary>
public class PlantEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long CreatedAt { get; init; }
    public long? UpdatedAt { get; set; }

    public PlantEntity(string name, string scientificName)
    {
        Name = name;
        ScientificName = scientificName;

        CreatedAt = DateTimeOffset.Now.ToUnixTimeSeconds();
    }

    public static PlantEntity Create(string name, string scientificName)
    {
        var plant = new PlantEntity(name: name, scientificName: scientificName);

        return plant;
    }
}
