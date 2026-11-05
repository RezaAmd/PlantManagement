namespace Metadata.Domain;

/// <summary>
/// نقش نمونه والد در رویداد تکثیر؛ مانند donor، scion یا rootstock.
/// </summary>
public class ParentRoleEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
}
