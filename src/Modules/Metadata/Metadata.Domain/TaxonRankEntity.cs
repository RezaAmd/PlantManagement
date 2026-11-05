namespace Metadata.Domain;

/// <summary>
/// رتبه علمی مانند Kingdom، Family، Genus و Species.
/// </summary>
public class TaxonRankEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public int SortOrder { get; set; }

    public ICollection<TaxonEntity> Taxa { get; set; } = new List<TaxonEntity>();
}
