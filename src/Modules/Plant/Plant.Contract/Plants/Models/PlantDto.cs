namespace Plant.Contract.Plants.Models;

public record PlantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PlantImageDto? Image { get; set; }
    public long CreatedAt { get; set; }
    public long? UpdatedAt { get; set; }
}
