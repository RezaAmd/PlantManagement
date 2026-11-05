using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// نیاز عمومی گیاه به یک پارامتر محیطی؛ بازه‌ها در صورت نامشخص بودن nullable هستند.
/// </summary>
public class PlantCareRequirementEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public Guid EnvironmentalParameterId { get; set; }
    public Guid? UnitOfMeasurementId { get; set; }
    public decimal? MinimumValue { get; set; }
    public decimal? MaximumValue { get; set; }
    public decimal? RecommendedValue { get; set; }
    public string? Notes { get; set; }

    public PlantDefinitionEntity PlantDefinition { get; set; } = null!;
}
