using Microsoft.EntityFrameworkCore;
using Plant.Application.Plants.Mappers;
using Plant.Contract.PlantObservations.Models;

namespace Plant.Application.Plants.Queries.GetPlantObservationList;

internal sealed class GetPlantObservationListQueryHandler(
    IPlantDbContext context
    ) : IRequestHandler<GetPlantObservationListQuery, IEnumerable<PlantObservationDto>>
{
    public async Task<IEnumerable<PlantObservationDto>> Handle(
        GetPlantObservationListQuery request,
        CancellationToken cancellationToken)
    {
        var mapper = new PlantObservationMapper();

        var query = context.PlantObservations.AsNoTracking();

        if (request.PlantId.HasValue)
            query = query.Where(x => x.PlantId == request.PlantId.Value);

        return await query
            .OrderByDescending(x => x.ObservedAt)
            .Select(x => mapper.ToDto(x))
            .ToListAsync(cancellationToken);
    }
}
