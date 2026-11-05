using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// بسترهای مناسب تعریف گیاه و اولویت یا توضیح استفاده از آن‌ها.
/// </summary>
public class PlantSubstrateRequirementEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public Guid SubstrateId { get; set; }
    public bool IsRecommended { get; set; } = true;
    public string? Notes { get; set; }

    public PlantDefinitionEntity PlantDefinition { get; set; } = null!;
}
