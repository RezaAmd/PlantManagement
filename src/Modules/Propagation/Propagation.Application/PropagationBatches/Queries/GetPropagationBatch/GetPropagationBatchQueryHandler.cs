using Microsoft.EntityFrameworkCore;
using Propagation.Application.Mappers;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Queries.GetPropagationBatch;

internal sealed class GetPropagationBatchQueryHandler(IPropagationDbContext context)
    : IRequestHandler<GetPropagationBatchQuery, PropagationBatchDetailsDto?>
{
    public async Task<PropagationBatchDetailsDto?> Handle(GetPropagationBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await context.PropagationBatches.AsNoTracking()
            .Include(batch => batch.Stages.OrderBy(stage => stage.CreatedAt).ThenBy(stage => stage.Id))
            .ThenInclude(stage => stage.Records.OrderBy(record => record.CreatedAt).ThenBy(record => record.Id))
            .SingleOrDefaultAsync(batch => batch.Id == request.Id, cancellationToken);
        return batch is null ? null : new PropagationBatchDetailsDto(new PropagationBatchMapper().ToDto(batch),
            batch.Stages.Select(stage => new PropagationStageDto(stage.Id, stage.Title, stage.Description,
                stage.CreatedAt, stage.CompletedAt, stage.Records.Select(record => new PropagationRecordDto(
                    record.Id, (byte)record.Type, record.Title, record.Description, record.CreatedAt)).ToList())).ToList());
    }
}
