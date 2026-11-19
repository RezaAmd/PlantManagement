using SharedKernel.Domain.Primitives;
using Propagation.Application.PropagationBatches.Commands;

namespace Propagation.Application.PropagationBatches.Commands.EditStage;

public sealed class EditPropagationStageCommand : IRequest<string?>
{
    public Guid BatchId { get; set; }
    public Guid StageId { get; set; }
    public TimelineOperation Operation { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}
