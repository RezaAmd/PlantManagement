using Production.Domain.Enums;

namespace Production.Domain;

public class PropagationBatchEntity : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public Guid? PlantId { get; set; }
    public PropagationMethod Method { get; set; }
    public string? Description { get; set; }
    public long? StartedAt { get; set; }
    public long CreatedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public ICollection<PropagationStageEntity> Stages { get; set; } = [];
}
