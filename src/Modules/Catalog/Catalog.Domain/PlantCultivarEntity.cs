using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// رقم یا واریته کشت‌شده مرتبط با تعریف مرجع گیاه.
/// </summary>
public class PlantCultivarEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public string Name { get; set; } = null!;
    public string? RegistrationCode { get; set; }
    public string? Description { get; set; }

    public PlantDefinitionEntity PlantDefinition { get; set; } = null!;
}
