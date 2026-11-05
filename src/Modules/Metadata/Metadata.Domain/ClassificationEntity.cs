namespace Metadata.Domain;

/// <summary>
/// مقدار یک دسته‌بندی؛ مانند زینتی، آپارتمانی یا گرمسیری.
/// </summary>
public class ClassificationEntity : BaseEntity
{
    public Guid ClassificationTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ClassificationTypeEntity ClassificationType { get; set; } = null!;
}
