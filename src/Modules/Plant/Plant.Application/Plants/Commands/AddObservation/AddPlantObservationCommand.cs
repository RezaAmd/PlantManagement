using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Commands.AddObservation;

public sealed record AddPlantObservationCommand : IRequest<Result>
{
    public Guid PlantId { get; set; }
    public string Note { get; set; } = string.Empty;
    public decimal? Value { get; set; }
    public string? Unit { get; set; }
    public long? ObservedAt { get; set; }
}
