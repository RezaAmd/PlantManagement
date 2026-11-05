using SharedKernel.Domain;

namespace Catalog.Domain;

/// <summary>
/// تصویر یا رسانه مرجع در دانشنامه گیاه.
/// </summary>
public class PlantMediaEntity : BaseEntity
{
    public Guid PlantDefinitionId { get; set; }
    public string FileUrl { get; set; } = null!;
    public MediaKind MediaKind { get; set; } = MediaKind.Image;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Source { get; set; }
    public bool IsVerified { get; set; }

    public PlantDefinitionEntity PlantDefinition { get; set; } = null!;
}
