using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// تعریف مرجع یک گیاه در دانشنامه؛ نه یک نمونه فیزیکی.
/// </summary>
public class PlantDefinitionEntity : BaseEntity
{
    public Guid? TaxonId { get; set; }
    public string ScientificName { get; set; } = null!;
    public string? CommonName { get; set; }
    public string? Description { get; set; }
    public string? OriginRegion { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<PlantCultivarEntity> Cultivars { get; set; } = new List<PlantCultivarEntity>();
    public ICollection<PlantClassificationEntity> Classifications { get; set; } = new List<PlantClassificationEntity>();
    public ICollection<PlantCareRequirementEntity> CareRequirements { get; set; } = new List<PlantCareRequirementEntity>();
    public ICollection<PlantSubstrateRequirementEntity> SubstrateRequirements { get; set; } = new List<PlantSubstrateRequirementEntity>();
    public ICollection<PlantMediaEntity> Media { get; set; } = new List<PlantMediaEntity>();
}
