using Propagation.Contract.PropagationBatches.Models;
using SharedKernel.Domain.Primitives;

namespace Propagation.Application.PropagationBatches.Queries.PropagationBatchList;

public sealed class PropagationBatchListQuery : IRequest<IEnumerable<PropagationBatchDto>>
{
}
