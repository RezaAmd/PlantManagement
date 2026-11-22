using Media.Domain.Enums;
using SharedKernel.Domain;

namespace Media.Domain.Entities;

public class MediaAttachmentEntity : BaseEntity
{
    public Guid MediaAssetId { get; set; }
    public string OwnerType { get; set; }
    public Guid OwnerId { get; set; }
    public MediaAttachmentRole Role { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }
    public string? Caption { get; set; }
    public long CreatedAt { get; set; }

    private MediaAttachmentEntity() { }

    public static MediaAttachmentEntity Create(
        Guid mediaAssetId,
        string ownerType,
        Guid ownerId,
        MediaAttachmentRole role,
        int sortOrder = 0,
        bool isPrimary = false,
        string? caption = null)
    {
        return new MediaAttachmentEntity
        {
            Id = Guid.NewGuid(),
            MediaAssetId = mediaAssetId,
            OwnerType = ownerType,
            OwnerId = ownerId,
            Role = role,
            SortOrder = sortOrder,
            IsPrimary = isPrimary,
            Caption = caption,
            CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
    }
}
