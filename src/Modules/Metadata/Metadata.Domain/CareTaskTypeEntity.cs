namespace Metadata.Domain;

/// <summary>
/// نوع فعالیت مراقبتی؛ مانند آبیاری، هرس یا کوددهی.
/// </summary>
public class CareTaskTypeEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
