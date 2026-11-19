using SharedKernel.Domain.Primitives;

namespace Propagation.Application.PropagationBatches.Queries.GetPropagationBatch;

public sealed record GetPropagationBatchQuery(Guid Id) : IRequest<PropagationBatchDetailsDto?>;
