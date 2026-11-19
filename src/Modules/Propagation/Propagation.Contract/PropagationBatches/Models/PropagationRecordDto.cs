namespace Propagation.Contract.PropagationBatches.Models;

public sealed record PropagationRecordDto(Guid Id, byte Type, string Title, string? Description, long CreatedAt);
