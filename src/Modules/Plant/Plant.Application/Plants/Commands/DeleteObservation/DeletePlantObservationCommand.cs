using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Commands.DeleteObservation;

public sealed record DeletePlantObservationCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
