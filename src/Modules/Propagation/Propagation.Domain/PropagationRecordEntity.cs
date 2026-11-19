using Production.Domain.Enums;

namespace Production.Domain;

public class PropagationRecordEntity : BaseEntity
{
    public Guid StageId { get; set; }
    public PropagationRecordType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long CreatedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
}
