namespace Propagation.Contract.PropagationBatches.Models;

public sealed record PropagationStageDto(Guid Id, string Title, string? Description, long CreatedAt, long? CompletedAt, IReadOnlyList<PropagationRecordDto> Records);
