namespace Plant.Contract.Plants.Models;

public record PlantImageDto
{
    public Guid MediaAssetId { get; set; }
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
}
