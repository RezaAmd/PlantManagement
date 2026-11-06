using Production.Domain.Enums;

namespace Production.Domain;

public class PropagationQuantityRecordEntity : BaseEntity
{
    public Guid BatchId { get; set; }
    public Guid StageId { get; set; }
    public PropagationQuantityRecordType Type { get; set; } = PropagationQuantityRecordType.Initial;
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public long CreatedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
}
