using Media.Domain.Enums;
using SharedKernel.Domain;

namespace Media.Domain.Entities;

public class MediaAssetEntity : BaseEntity
{
    public string FileName { get; set; }
    public string StorageKey { get; set; }
    public string MimeType { get; set; }
    public string Extension { get; set; }
    public long FileSize { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public string Checksum { get; set; }
    public MediaStatus Status { get; set; }
    public long CreatedAt { get; init; }

    private MediaAssetEntity() { }

    public static MediaAssetEntity Create(
        string fileName,
        string storageKey,
        string mimeType,
        string extension,
        long fileSize,
        int? width = null,
        int? height = null,
        string? checksum = null)
    {
        return new MediaAssetEntity
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            StorageKey = storageKey,
            MimeType = mimeType,
            Extension = extension,
            FileSize = fileSize,
            Width = width,
            Height = height,
            Checksum = checksum,
            Status = MediaStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }
}
