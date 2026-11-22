using Media.Domain.Enums;

namespace Media.Domain.Entities;

public class MediaVariantEntity : BaseEntity
{
    public Guid MediaAssetId { get; private set; }
    public MediaVariantType VariantType { get; private set; }
    public string StorageKey { get; private set; }
    public string MimeType { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public long FileSize { get; private set; }

    private MediaVariantEntity() { }

    public static MediaVariantEntity Create(
        Guid mediaAssetId,
        MediaVariantType variantType,
        string storageKey,
        string mimeType,
        int width,
        int height,
        long fileSize)
    {
        return new MediaVariantEntity
        {
            Id = Guid.NewGuid(),
            MediaAssetId = mediaAssetId,
            VariantType = variantType,
            StorageKey = storageKey,
            MimeType = mimeType,
            Width = width,
            Height = height,
            FileSize = fileSize
        };
    }

}
