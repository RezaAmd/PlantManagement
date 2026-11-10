using Propagation.Contract.PropagationBatches.Enums;

namespace Propagation.Contract.PropagationBatches.Models;

public record PropagationBatchDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid? PlantId { get; set; }
    public PropagationMethod Method { get; set; }
    public string? Description { get; set; }
    public long? StartedAt { get; set; }
    public long CreatedAt { get; set; }
}
