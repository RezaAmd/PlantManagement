using Media.Contract;
using SharedKernel.Application.Mediator;
using SharedKernel.Domain.Primitives;

namespace Media.Application;

internal sealed record UploadMediaCommand(UploadMediaRequest Request) : IRequest<MediaDto>;
internal sealed record UploadTemporaryMediaCommand(UploadTemporaryMediaRequest Request) : IRequest<TemporaryMediaDto>;
internal sealed record GetTemporaryMediaQuery(Guid AssetId, Guid UploaderId) : IRequest<TemporaryMediaDto>;
internal sealed record DeleteTemporaryMediaCommand(Guid AssetId, Guid UploaderId) : IRequest<bool>;
internal sealed record FinalizeTemporaryMediaCommand(Guid AssetId, Guid UploaderId, AttachmentRequest Request) : IRequest<AttachmentDto>;
internal sealed record CleanupExpiredTemporaryMediaCommand : IRequest<int>;
internal sealed record GetMediaByIdQuery(Guid AssetId) : IRequest<MediaDto>;
internal sealed record GetMediaFileQuery(Guid AssetId, MediaVariantType? Variant) : IRequest<MediaFileDto>;
internal sealed record GetOwnerMediaQuery(MediaOwner Owner) : IRequest<IReadOnlyList<AttachmentDto>>;
internal sealed record GetPrimaryMediaQuery(string OwnerType, IReadOnlyList<Guid> OwnerIds) : IRequest<IReadOnlyList<OwnerMediaSummaryDto>>;
internal sealed record AttachMediaCommand(Guid AssetId, AttachmentRequest Request) : IRequest<AttachmentDto>;
internal sealed record DetachMediaCommand(MediaOwner Owner, Guid AttachmentId) : IRequest<bool>;
internal sealed record ReorderAttachmentsCommand(MediaOwner Owner, IReadOnlyList<Guid> AttachmentIds) : IRequest<bool>;
internal sealed record SetPrimaryAttachmentCommand(MediaOwner Owner, Guid AttachmentId) : IRequest<bool>;
internal sealed record DeleteMediaCommand(Guid AssetId) : IRequest<bool>;

internal sealed class MediaService(IMediator mediator) : IMediaService
{
    public Task<MediaDto> UploadMediaAsync(UploadMediaRequest request, CancellationToken cancellationToken = default) =>
        mediator.Send(new UploadMediaCommand(request), cancellationToken);

    public Task<TemporaryMediaDto> UploadTemporaryMediaAsync(UploadTemporaryMediaRequest request, CancellationToken cancellationToken = default) =>
        mediator.Send(new UploadTemporaryMediaCommand(request), cancellationToken);

    public Task<TemporaryMediaDto> GetTemporaryMediaAsync(Guid assetId, Guid uploaderId, CancellationToken cancellationToken = default) =>
        mediator.Send(new GetTemporaryMediaQuery(assetId, uploaderId), cancellationToken);

    public Task<bool> DeleteTemporaryMediaAsync(Guid assetId, Guid uploaderId, CancellationToken cancellationToken = default) =>
        mediator.Send(new DeleteTemporaryMediaCommand(assetId, uploaderId), cancellationToken);

    public Task<AttachmentDto> FinalizeTemporaryMediaAsync(Guid assetId, Guid uploaderId, AttachmentRequest request, CancellationToken cancellationToken = default) =>
        mediator.Send(new FinalizeTemporaryMediaCommand(assetId, uploaderId, request), cancellationToken);

    public Task<int> CleanupExpiredTemporaryMediaAsync(CancellationToken cancellationToken = default) =>
        mediator.Send(new CleanupExpiredTemporaryMediaCommand(), cancellationToken);

    public Task<MediaDto> GetMediaByIdAsync(Guid assetId, CancellationToken cancellationToken = default) =>
        mediator.Send(new GetMediaByIdQuery(assetId), cancellationToken);

    public Task<MediaFileDto> GetMediaFileAsync(Guid assetId, MediaVariantType? variant, CancellationToken cancellationToken = default) =>
        mediator.Send(new GetMediaFileQuery(assetId, variant), cancellationToken);

    public Task<IReadOnlyList<AttachmentDto>> GetOwnerMediaAsync(MediaOwner owner, CancellationToken cancellationToken = default) =>
        mediator.Send(new GetOwnerMediaQuery(owner), cancellationToken);

    public Task<IReadOnlyList<OwnerMediaSummaryDto>> GetPrimaryMediaAsync(string ownerType, IReadOnlyList<Guid> ownerIds, CancellationToken cancellationToken = default) =>
        mediator.Send(new GetPrimaryMediaQuery(ownerType, ownerIds), cancellationToken);

    public Task<AttachmentDto> AttachMediaAsync(Guid assetId, AttachmentRequest request, CancellationToken cancellationToken = default) =>
        mediator.Send(new AttachMediaCommand(assetId, request), cancellationToken);

    public Task<bool> DetachMediaAsync(MediaOwner owner, Guid attachmentId, CancellationToken cancellationToken = default) =>
        mediator.Send(new DetachMediaCommand(owner, attachmentId), cancellationToken);

    public Task<bool> ReorderAttachmentsAsync(MediaOwner owner, IReadOnlyList<Guid> attachmentIds, CancellationToken cancellationToken = default) =>
        mediator.Send(new ReorderAttachmentsCommand(owner, attachmentIds), cancellationToken);

    public Task<bool> SetPrimaryAttachmentAsync(MediaOwner owner, Guid attachmentId, CancellationToken cancellationToken = default) =>
        mediator.Send(new SetPrimaryAttachmentCommand(owner, attachmentId), cancellationToken);

    public Task<bool> DeleteMediaAsync(Guid assetId, CancellationToken cancellationToken = default) =>
        mediator.Send(new DeleteMediaCommand(assetId), cancellationToken);
}
