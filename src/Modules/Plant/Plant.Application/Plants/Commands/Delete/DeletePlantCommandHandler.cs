using SharedKernel.Application.Exceptions;

namespace Plant.Application.Plants.Commands.Delete;

internal class DeletePlantCommandHandler(
    IPlantDbContext context
    ) : IRequestHandler<DeletePlantCommand, Result>
{
    public async Task<Result> Handle(DeletePlantCommand request, CancellationToken cancellationToken)
    {
        var plant = await context.Plants.FindAsync(request.Id, cancellationToken);

        if (plant is null)
            throw new NotFoundRecordException("رکورد گیاه مورد نظر یافت نشد.");

        plant.Delete();

        return await context.SaveChangeAsync(cancellationToken);
    }
}
