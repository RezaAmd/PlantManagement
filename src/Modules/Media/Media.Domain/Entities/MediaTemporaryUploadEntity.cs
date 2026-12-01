namespace Media.Domain.Entities;

/// <summary>
/// Marks an uploaded asset as an unattached temporary upload owned by an upload session.
/// Removing this row is the single source of truth for finalization.
/// </summary>
public class MediaTemporaryUploadEntity
{
    public Guid MediaAssetId { get; set; }
    public long ExpiresAt { get; set; }
    public long CreatedAt { get; set; }

    private MediaTemporaryUploadEntity() { }

    public static MediaTemporaryUploadEntity Create(Guid mediaAssetId, DateTimeOffset expiresAt)
    {
        return new MediaTemporaryUploadEntity
        {
            MediaAssetId = mediaAssetId,
            ExpiresAt = expiresAt.ToUnixTimeMilliseconds(),
            CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }
}
