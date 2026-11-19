using Propagation.Contract.PropagationBatches.Enums;
using SharedKernel.Domain.Primitives;

namespace Propagation.Application.PropagationBatches.Commands.Add;

public sealed record AddPropagationBatchesCommand : IRequest<Result<AddPropagationBatchesCommandResponse>>
{
    public PropagationMethod Method { get; set; }
    public string FirstStageTitle { get; set; } = string.Empty;
    public Guid? PlantId { get; set; }
    public string? Description { get; set; }
}
