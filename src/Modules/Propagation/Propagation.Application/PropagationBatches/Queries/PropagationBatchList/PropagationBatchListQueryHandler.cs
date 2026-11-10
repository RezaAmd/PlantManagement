using Microsoft.EntityFrameworkCore;
using Propagation.Application.Mappers;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Queries.PropagationBatchList;

internal sealed class PropagationBatchListQueryHandler(
    IPropagationDbContext context
    ) : IRequestHandler<PropagationBatchListQuery, IEnumerable<PropagationBatchDto>>
{
    public async Task<IEnumerable<PropagationBatchDto>> Handle(PropagationBatchListQuery request, CancellationToken cancellationToken)
    {
        PropagationBatchMapper mapper = new();

        return await context.PropagationBatches.AsNoTracking()
            .Select(x => mapper.ToDto(x))
            .ToListAsync(cancellationToken);
    }
}
