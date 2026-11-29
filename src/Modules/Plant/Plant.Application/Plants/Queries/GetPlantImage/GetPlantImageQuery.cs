using Plant.Contract.Plants.Models;
using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Queries.GetPlantImage;

public sealed record GetPlantImageQuery(Guid PlantId) : IRequest<PlantImageDto?>;
