using SharedKernel.Domain.Primitives;

namespace Propagation.Application.PropagationBatches.Add;

public sealed record PropagationBatchesCommand : IRequest<Result>
{
}
