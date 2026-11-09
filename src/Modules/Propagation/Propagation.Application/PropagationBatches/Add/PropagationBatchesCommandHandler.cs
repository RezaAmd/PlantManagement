using Propagation.Application.Abstractions;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Add
{
    internal sealed class PropagationBatchesCommandHandler(
        IPropagationDbContext propagationDbContext
        ) : IRequestHandler<PropagationBatchesCommand, Result>
    {
        public Task<Result> Handle(PropagationBatchesCommand request, CancellationToken cancellationToken)
        {

            throw new NotImplementedException();
        }
    }
}
