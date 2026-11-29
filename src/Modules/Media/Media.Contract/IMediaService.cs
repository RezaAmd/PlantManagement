using Media.Contract.Enums;

namespace Media.Contract;

public sealed record MediaOwner(string OwnerType, Guid OwnerId);
public sealed record AttachmentRequest(MediaOwner Owner, MediaAttachmentRole Role, string? Caption = null, int SortOrder = 0, bool IsPrimary = false);
public sealed record UploadMediaRequest(Stream Content, string FileName, string? ContentType = null, AttachmentRequest? Attachment = null);
public sealed record UploadTemporaryMediaRequest(Stream Content, string FileName, Guid UploaderId, string? ContentType = null, TimeSpan? Lifetime = null);
public sealed record VariantDto(MediaVariantType Type, string ContentType, int Width, int Height, long Size);
public sealed record MediaDto(Guid Id, string FileName, string ContentType, long Size, int? Width, int? Height, MediaStatus Status, IReadOnlyList<VariantDto> Variants);
public sealed record TemporaryMediaDto(Guid Id, string FileName, string ContentType, long Size, int? Width, int? Height, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt, IReadOnlyList<VariantDto> Variants);
public sealed record AttachmentDto(Guid Id, Guid AssetId, MediaOwner Owner, MediaAttachmentRole Role, string? Caption, int SortOrder, bool IsPrimary);
public sealed record MediaFileDto(Stream Content, string FileName, string ContentType, long Size);
public sealed record OwnerMediaSummaryDto(Guid OwnerId, Guid AttachmentId, Guid AssetId, MediaAttachmentRole Role, string? Caption, string ContentType, int? Width, int? Height, bool IsImage, bool HasThumbnail);

public interface IMediaService
{
    Task<MediaDto> UploadMediaAsync(UploadMediaRequest request, CancellationToken cancellationToken = default);
    Task<TemporaryMediaDto> UploadTemporaryMediaAsync(UploadTemporaryMediaRequest request, CancellationToken cancellationToken = default);
    Task<TemporaryMediaDto> GetTemporaryMediaAsync(Guid assetId, Guid uploaderId, CancellationToken cancellationToken = default);
    Task<bool> DeleteTemporaryMediaAsync(Guid assetId, Guid uploaderId, CancellationToken cancellationToken = default);
    Task<AttachmentDto> FinalizeTemporaryMediaAsync(Guid assetId, Guid uploaderId, AttachmentRequest request, CancellationToken cancellationToken = default);
    Task<int> CleanupExpiredTemporaryMediaAsync(CancellationToken cancellationToken = default);
    Task<MediaDto> GetMediaByIdAsync(Guid assetId, CancellationToken cancellationToken = default);
    Task<MediaFileDto> GetMediaFileAsync(Guid assetId, MediaVariantType? variant, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AttachmentDto>> GetOwnerMediaAsync(MediaOwner owner, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OwnerMediaSummaryDto>> GetPrimaryMediaAsync(string ownerType, IReadOnlyList<Guid> ownerIds, CancellationToken cancellationToken = default);
    Task<AttachmentDto> AttachMediaAsync(Guid assetId, AttachmentRequest request, CancellationToken cancellationToken = default);
    Task<bool> DetachMediaAsync(MediaOwner owner, Guid attachmentId, CancellationToken cancellationToken = default);
    Task<bool> ReorderAttachmentsAsync(MediaOwner owner, IReadOnlyList<Guid> attachmentIds, CancellationToken cancellationToken = default);
    Task<bool> SetPrimaryAttachmentAsync(MediaOwner owner, Guid attachmentId, CancellationToken cancellationToken = default);
    Task<bool> DeleteMediaAsync(Guid assetId, CancellationToken cancellationToken = default);
}
