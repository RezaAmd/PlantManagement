namespace Propagation.Contract.PropagationBatches.Models;

public sealed record PropagationBatchDetailsDto(PropagationBatchDto Batch, IReadOnlyList<PropagationStageDto> Stages);
