using Microsoft.EntityFrameworkCore;
using Plant.Application.Abstractions;
using Plant.Application.Plants.Mappers;
using Plant.Contract.Plants.Models;

namespace Plant.Application.Plants.Queries.GetPlantList;

internal sealed class GetPlantListQueryHandler(
    IPlantDbContext plantDbContext
    ) : IRequestHandler<GetPlantListQuery, IEnumerable<PlantDto>>
{
    public async Task<IEnumerable<PlantDto>> Handle(GetPlantListQuery request, CancellationToken cancellationToken)
    {
        var mapper = new PlantMapper();
        return await plantDbContext.Plants.AsNoTracking()
            .Select(x => mapper.ToDto(x)).ToListAsync();
    }
}
