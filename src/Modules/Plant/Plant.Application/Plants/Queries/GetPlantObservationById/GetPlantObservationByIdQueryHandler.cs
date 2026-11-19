using Microsoft.EntityFrameworkCore;
using Plant.Application.Plants.Mappers;
using Plant.Contract.PlantObservations.Models;
using SharedKernel.Application.Exceptions;

namespace Plant.Application.Plants.Queries.GetPlantObservationById;

internal sealed class GetPlantObservationByIdQueryHandler(
    IPlantDbContext context
    ) : IRequestHandler<GetPlantObservationByIdQuery, PlantObservationDto>
{
    public async Task<PlantObservationDto> Handle(
        GetPlantObservationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var mapper = new PlantObservationMapper();

        var observation = await context.PlantObservations
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => mapper.ToDto(x))
            .FirstOrDefaultAsync(cancellationToken);

        NotFoundRecordException.ThrowIfNull(observation, "مشاهده گیاه یافت نشد.");

        return observation;
    }
}
