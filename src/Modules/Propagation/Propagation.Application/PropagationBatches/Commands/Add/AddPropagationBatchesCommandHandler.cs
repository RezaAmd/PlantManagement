using Production.Domain;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Commands.Add;

internal sealed class AddPropagationBatchesCommandHandler(
    IPropagationDbContext propagationDbContext
    ) : IRequestHandler<AddPropagationBatchesCommand, Result<AddPropagationBatchesCommandResponse>>
{
    public async Task<Result<AddPropagationBatchesCommandResponse>> Handle(AddPropagationBatchesCommand request, CancellationToken cancellationToken)
    {
        var stage = PropagationStageEntity.Create(request.FirstStageTitle);

        var propagationBatch = PropagationBatchEntity.Create(method: request.Method, firstStage: stage);

        propagationBatch.PlantId = request.PlantId;
        propagationBatch.Description = request.Description;

        await propagationDbContext.PropagationBatches.AddAsync(propagationBatch, cancellationToken);

        var saveResult = await propagationDbContext.SaveChangeAsync(cancellationToken);

        if (saveResult.IsSuccess)
        {
            return Result.Ok(new AddPropagationBatchesCommandResponse { Id = propagationBatch.Id });
        }

        return Result.Fail();
    }
}
