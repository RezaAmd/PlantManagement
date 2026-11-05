namespace Metadata.Domain;

/// <summary>
/// روش مشخص تکثیر؛ مانند قلمه، بذر، تقسیم یا پیوند.
/// </summary>
public class PropagationMethodEntity : BaseEntity
{
    public Guid PropagationTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public PropagationTypeEntity PropagationType { get; set; } = null!;
}
