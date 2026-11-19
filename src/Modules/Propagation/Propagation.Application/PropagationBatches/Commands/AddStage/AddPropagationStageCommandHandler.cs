using Production.Domain;
using SharedKernel.Application.Exceptions;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Commands.AddStage;

internal sealed class AddPropagationStageCommandHandler(
    IPropagationDbContext context
    ) : IRequestHandler<AddPropagationStageCommand, Result>
{
    public async Task<Result> Handle(AddPropagationStageCommand request, CancellationToken cancellationToken)
    {
        var propagation = await context.PropagationBatches.FindAsync(request.BatchId, cancellationToken);

        NotFoundRecordException.ThrowIfNull(propagation, "رکورد تکثیر یافت نشد.");

        var stage = PropagationStageEntity.Create(request.Title);
        stage.BatchId = request.BatchId;
        stage.Description = request.Description;

        propagation.Stages.Add(stage);

        await context.SaveChangeAsync(cancellationToken);

        return Result.Ok();
    }
}
