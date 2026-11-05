namespace Metadata.Domain;

/// <summary>
/// بستر کشت مانند کوکوپیت، پرلیت یا پیت‌ماس.
/// </summary>
public class SubstrateEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
