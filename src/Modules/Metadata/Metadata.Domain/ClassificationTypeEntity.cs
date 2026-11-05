namespace Metadata.Domain;

/// <summary>
/// نوع دسته‌بندی کاربردی؛ مانند کاربرد، اقلیم یا فرم رشد.
/// </summary>
public class ClassificationTypeEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ClassificationEntity> Classifications { get; set; } = new List<ClassificationEntity>();
}
