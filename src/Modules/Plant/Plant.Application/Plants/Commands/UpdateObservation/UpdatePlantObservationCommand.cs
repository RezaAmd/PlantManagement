using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Commands.UpdateObservation;

public sealed record UpdatePlantObservationCommand : IRequest<Result>
{
    public Guid Id { get; set; }
    public string Note { get; set; } = string.Empty;
    public decimal? Value { get; set; }
    public string? Unit { get; set; }
    public long? ObservedAt { get; set; }
}
