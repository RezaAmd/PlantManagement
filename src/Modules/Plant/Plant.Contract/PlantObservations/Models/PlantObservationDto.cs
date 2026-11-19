namespace Plant.Contract.PlantObservations.Models;

public record PlantObservationDto
{
    public Guid Id { get; set; }
    public Guid PlantId { get; set; }
    public string Note { get; set; } = string.Empty;
    public decimal? Value { get; set; }
    public string? Unit { get; set; }
    public long ObservedAt { get; set; }
    public long CreatedAt { get; set; }
}
