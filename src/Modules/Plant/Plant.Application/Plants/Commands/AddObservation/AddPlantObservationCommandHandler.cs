using Microsoft.EntityFrameworkCore;
using Plant.Domain;

namespace Plant.Application.Plants.Commands.AddObservation;

internal sealed class AddPlantObservationCommandHandler(
    IPlantDbContext context
    ) : IRequestHandler<AddPlantObservationCommand, Result>
{
    public async Task<Result> Handle(AddPlantObservationCommand request, CancellationToken cancellationToken)
    {
        var plantExists = await context.Plants
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.PlantId, cancellationToken);

        if (plantExists is false)
            return Result.Fail("گیاه مورد نظر یافت نشد.");

        var observation = PlantObservationEntity.Create(
            plantId: request.PlantId,
            note: request.Note,
            observedAt: request.ObservedAt,
            value: request.Value,
            unit: request.Unit);

        await context.PlantObservations.AddAsync(observation, cancellationToken);
        return await context.SaveChangeAsync(cancellationToken);
    }
}
