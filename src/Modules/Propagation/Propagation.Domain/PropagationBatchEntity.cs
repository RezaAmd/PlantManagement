using Propagation.Contract.PropagationBatches.Enums;

namespace Production.Domain;

public class PropagationBatchEntity : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public Guid? PlantId { get; set; }
    public PropagationMethod Method { get; set; }
    public string? Description { get; set; }
    public long? StartedAt { get; set; }
    public long CreatedAt { get; set; }

    public ICollection<PropagationStageEntity> Stages { get; set; } = [];

    protected PropagationBatchEntity() { }
    public PropagationBatchEntity(PropagationMethod method, PropagationStageEntity firstStage)
    {
        Method = method;

        Stages.Add(firstStage);

        StartedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public static PropagationBatchEntity Create(PropagationMethod method, PropagationStageEntity firstStage)
    {
        var entity = new PropagationBatchEntity(method: method, firstStage: firstStage);

        return entity;
    }
}
