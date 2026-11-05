namespace Plant.Domain;

/// <summary>
/// تصویر یا رسانه ثبت‌شده از یک نمونه فیزیکی در طول زمان.
/// </summary>
public class PlantMediaEntity : BaseEntity
{
    public Guid PlantId { get; set; }
    public string FileUrl { get; set; } = null!;
    public MediaKind MediaKind { get; set; } = MediaKind.Image;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset? CapturedAt { get; set; }

    public PlantEntity Plant { get; set; } = null!;
}
