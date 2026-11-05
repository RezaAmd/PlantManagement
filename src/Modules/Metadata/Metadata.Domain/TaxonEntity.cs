namespace Metadata.Domain;

/// <summary>
/// گره طبقه‌بندی علمی؛ مستقل از دسته‌بندی‌های کاربردی و تبار تکثیر.
/// </summary>
public class TaxonEntity : BaseEntity
{
    public Guid TaxonRankId { get; set; }
    public Guid? ParentTaxonId { get; set; }
    public string ScientificName { get; set; } = null!;
    public string? CommonName { get; set; }
    public string? Author { get; set; }

    public TaxonRankEntity TaxonRank { get; set; } = null!;
    public TaxonEntity? ParentTaxon { get; set; }
    public ICollection<TaxonEntity> Children { get; set; } = new List<TaxonEntity>();
}
