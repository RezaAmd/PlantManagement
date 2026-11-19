using SharedKernel.Application.Exceptions;

namespace Plant.Application.Plants.Commands.DeleteObservation;

internal sealed class DeletePlantObservationCommandHandler(
    IPlantDbContext context
    ) : IRequestHandler<DeletePlantObservationCommand, Result>
{
    public async Task<Result> Handle(DeletePlantObservationCommand request, CancellationToken cancellationToken)
    {
        var observation = await context.PlantObservations
            .FindAsync(new object[] { request.Id }, cancellationToken);

        NotFoundRecordException.ThrowIfNull(observation, "مشاهده گیاه یافت نشد.");

        context.PlantObservations.Remove(observation);

        return await context.SaveChangeAsync(cancellationToken);
    }
}
