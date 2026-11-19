namespace Plant.Domain;

public sealed class PlantObservationEntity : BaseEntity
{
    public Guid PlantId { get; private set; }
    public string Note { get; private set; }
    public decimal? Value { get; private set; }
    public string? Unit { get; private set; }
    public long ObservedAt { get; private set; }
    public long CreatedAt { get; init; }

    public PlantEntity? Plant { get; private set; }

    private PlantObservationEntity()
    {
        Note = string.Empty;
    }

    public PlantObservationEntity(Guid plantId, string note, long? observedAt = null)
    {
        if (plantId == Guid.Empty)
            throw new ArgumentNullException("Plant id cannot be empty.");

        PlantId = plantId;

        ArgumentException.ThrowIfNullOrEmpty(note);

        Note = note.Trim();

        if (observedAt.HasValue == false)
            observedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        ObservedAt = observedAt.Value;
        CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public static PlantObservationEntity Create(Guid plantId, string note,
        long? observedAt = null, decimal? value = null, string? unit = null)
    {
        var observation = new PlantObservationEntity(
            plantId: plantId,
            note: note,
            observedAt: observedAt)
        {
            Value = value,
            Unit = string.IsNullOrEmpty(unit) ? null : unit.Trim()
        };

        return observation;
    }

    public void Update(string note, decimal? value = null, string? unit = null, long? observedAt = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(note);

        Note = note.Trim();
        Value = value;
        Unit = string.IsNullOrWhiteSpace(unit) ? null : unit.Trim();

        if (observedAt.HasValue)
            ObservedAt = observedAt.Value;
    }
}
