using Plant.Contract.PlantObservations.Models;
using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Queries.GetPlantObservationById;

public sealed record GetPlantObservationByIdQuery : IRequest<PlantObservationDto>
{
    public Guid Id { get; set; }
}
