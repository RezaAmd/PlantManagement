using Plant.Contract.Plants.Models;
using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Queries.GetPlantList;

public record GetPlantListQuery : IRequest<IEnumerable<PlantDto>>
{
}
