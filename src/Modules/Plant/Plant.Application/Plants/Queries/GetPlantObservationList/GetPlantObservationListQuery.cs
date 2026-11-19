using Plant.Contract.PlantObservations.Models;
using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Queries.GetPlantObservationList;

public sealed record GetPlantObservationListQuery : IRequest<IEnumerable<PlantObservationDto>>
{
    public Guid? PlantId { get; set; }
}
