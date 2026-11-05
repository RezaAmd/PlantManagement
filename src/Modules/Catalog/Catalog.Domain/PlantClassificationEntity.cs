using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// رابطه چندبه‌چند تعریف گیاه با دسته‌بندی‌های کاربردی.
/// </summary>
public class PlantClassificationEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public Guid ClassificationId { get; set; }

    public PlantDefinitionEntity PlantDefinition { get; set; } = null!;
}
