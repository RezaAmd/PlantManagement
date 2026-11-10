namespace Production.Domain;

public class PropagationStageEntity : BaseEntity
{
    public Guid BatchId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? CompletedAt { get; set; }
    public long CreatedAt { get; set; }

    public ICollection<PropagationRecordEntity> Records { get; set; } = [];

    public PropagationStageEntity(string title)
    {
        Title = title;
        CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public static PropagationStageEntity Create(string title)
    {
        var entity = new PropagationStageEntity(title);

        return entity;
    }
}
