namespace Production.Domain;

public class PropagationStageEntity : BaseEntity
{
    public Guid BatchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public string? Description { get; set; }
    public long? CompletedAt { get; set; }
    public long CreatedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public ICollection<PropagationRecordEntity> Records { get; set; } = [];
}
