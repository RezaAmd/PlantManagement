using SharedKernel.Application.Exceptions;

namespace Plant.Application.Plants.Commands.UpdateObservation;

internal sealed class UpdatePlantObservationCommandHandler(
    IPlantDbContext context
    ) : IRequestHandler<UpdatePlantObservationCommand, Result>
{
    public async Task<Result> Handle(UpdatePlantObservationCommand request, CancellationToken cancellationToken)
    {
        var observation = await context.PlantObservations
            .FindAsync(new object[] { request.Id }, cancellationToken);

        NotFoundRecordException.ThrowIfNull(observation, "مشاهده گیاه یافت نشد.");

        observation.Update(
            note: request.Note,
            value: request.Value,
            unit: request.Unit,
            observedAt: request.ObservedAt);

        return await context.SaveChangeAsync(cancellationToken);
    }
}
