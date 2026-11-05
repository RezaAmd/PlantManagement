namespace Metadata.Domain;

/// <summary>
/// نوع کلی تکثیر؛ جنسی یا غیرجنسی.
/// </summary>
public class PropagationTypeEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<PropagationMethodEntity> Methods { get; set; } = new List<PropagationMethodEntity>();
}
