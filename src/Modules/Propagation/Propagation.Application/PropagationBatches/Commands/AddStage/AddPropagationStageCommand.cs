using SharedKernel.Domain.Primitives;

namespace Propagation.Application.PropagationBatches.Commands.AddStage;

public sealed record AddPropagationStageCommand : IRequest<Result>
{
    public Guid BatchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
