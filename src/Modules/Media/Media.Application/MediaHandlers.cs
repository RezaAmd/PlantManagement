using FluentValidation;
using Media.Application.Abstractions;
using Media.Contract;
using SharedKernel.Application.Exceptions;
using SharedKernel.Domain.Abstractions;
using System.Data;

namespace Media.Application;

internal sealed class MediaHandlers(IMediaDbContext context, IMediaStorageService storage) :
    IRequestHandler<UploadMediaCommand, MediaDto>,
    IRequestHandler<GetMediaByIdQuery, MediaDto>,
    IRequestHandler<GetMediaFileQuery, MediaFileDto>,
    IRequestHandler<GetOwnerMediaQuery, IReadOnlyList<AttachmentDto>>,
    IRequestHandler<AttachMediaCommand, AttachmentDto>,
    IRequestHandler<DetachMediaCommand, bool>,
    IRequestHandler<ReorderAttachmentsCommand, bool>,
    IRequestHandler<SetPrimaryAttachmentCommand, bool>,
    IRequestHandler<DeleteMediaCommand, bool>
{
    private IQueryable<MediaAssetEntity> Ready => context.MediaAssets.Where(asset => asset.Status == MediaStatus.Ready);

    private static void Validate(MediaOwner owner)
    {
        if (owner is null || owner.OwnerId == Guid.Empty || string.IsNullOrWhiteSpace(owner.OwnerType)
            || owner.OwnerType.Length > 64 || !owner.OwnerType.All(char.IsAsciiLetterOrDigit))
            throw new ValidationException("Invalid media owner.");
    }

    private IQueryable<MediaAttachmentEntity> Owned(MediaOwner owner)
    {
        Validate(owner);
        return context.MediaAttachments.Where(item => item.OwnerType == owner.OwnerType && item.OwnerId == owner.OwnerId);
    }

    private static MediaAttachmentEntity Create(Guid assetId, AttachmentRequest request)
    {
        Validate(request.Owner);
        if (!Enum.IsDefined(request.Role) || request.SortOrder < 0 || request.Caption?.Length > 500)
            throw new ValidationException("Invalid attachment role, order or caption.");
        return MediaAttachmentEntity.Create(assetId, request.Owner.OwnerType, request.Owner.OwnerId,
            request.Role, request.SortOrder, request.IsPrimary, request.Caption);
    }

    private static AttachmentDto Map(MediaAttachmentEntity row) => new(row.Id, row.MediaAssetId,
        new(row.OwnerType, row.OwnerId), row.Role, row.Caption, row.SortOrder, row.IsPrimary);

    private static MediaDto Map(MediaAssetEntity asset, IEnumerable<MediaVariantEntity> variants) =>
        new(asset.Id, asset.FileName, asset.MimeType, asset.FileSize, asset.Width, asset.Height, asset.Status,
            variants.OrderBy(item => item.VariantType).Select(item => new VariantDto(item.VariantType,
                item.MimeType, item.Width, item.Height, item.FileSize)).ToList());

    public async Task<MediaDto> Handle(UploadMediaCommand command, CancellationToken token)
    {
        var request = command.Request;
        var attachment = request.Attachment is null ? null : Create(Guid.Empty, request.Attachment);
        var stored = await storage.StoreAsync(request, token);
        var asset = stored.Asset;
        asset.Status = MediaStatus.Ready;
        context.MediaAssets.Add(asset);
        context.MediaVariants.AddRange(stored.Variants);
        if (attachment is not null)
        {
            attachment.MediaAssetId = asset.Id;
            context.MediaAttachments.Add(attachment);
        }
        try
        {
            await context.SaveChangeAsync(token);
        }
        catch
        {
            if (attachment is not null)
                context.Entry(attachment).State = EntityState.Detached;
            foreach (var variant in stored.Variants)
                context.Entry(variant).State = EntityState.Detached;
            context.Entry(asset).State = EntityState.Detached;
            if (!await context.MediaAssets.AsNoTracking().AnyAsync(item => item.Id == asset.Id, CancellationToken.None))
                foreach (var key in stored.Variants.Select(item => item.StorageKey).Append(asset.StorageKey))
                    storage.Delete(key);
            throw;
        }
        return Map(asset, stored.Variants);
    }

    public async Task<MediaDto> Handle(GetMediaByIdQuery query, CancellationToken token)
    {
        var asset = await Ready.AsNoTracking().SingleOrDefaultAsync(item => item.Id == query.AssetId, token)
            ?? throw new NotFoundRecordException("Media not found.");
        return Map(asset, await context.MediaVariants.AsNoTracking().Where(item => item.MediaAssetId == asset.Id).ToListAsync(token));
    }

    public async Task<MediaFileDto> Handle(GetMediaFileQuery query, CancellationToken token)
    {
        var asset = await Ready.AsNoTracking().SingleOrDefaultAsync(item => item.Id == query.AssetId, token)
            ?? throw new NotFoundRecordException("Media not found.");
        if (query.Variant is null)
            return new(storage.Open(asset.StorageKey), asset.FileName, asset.MimeType, asset.FileSize);
        var variant = await context.MediaVariants.AsNoTracking().SingleOrDefaultAsync(item =>
            item.MediaAssetId == asset.Id && item.VariantType == query.Variant, token)
            ?? throw new NotFoundRecordException("Variant not found.");
        return new(storage.Open(variant.StorageKey), Path.ChangeExtension(asset.FileName, ".jpg"), variant.MimeType, variant.FileSize);
    }

    public async Task<IReadOnlyList<AttachmentDto>> Handle(GetOwnerMediaQuery query, CancellationToken token) =>
        (await Owned(query.Owner).AsNoTracking().OrderBy(item => item.SortOrder).ThenBy(item => item.Id).ToListAsync(token))
            .Select(Map).ToList();

    public async Task<AttachmentDto> Handle(AttachMediaCommand command, CancellationToken token)
    {
        var row = Create(command.AssetId, command.Request);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        if (!await Ready.AnyAsync(asset => asset.Id == command.AssetId, token))
            throw new NotFoundRecordException("Media not found.");
        if (await Owned(command.Request.Owner).AnyAsync(item => item.MediaAssetId == command.AssetId && item.Role == row.Role, token))
            throw new ValidationException("Duplicate attachment.");
        if (row.IsPrimary)
            await Owned(command.Request.Owner).Where(item => item.IsPrimary)
                .ExecuteUpdateAsync(update => update.SetProperty(item => item.IsPrimary, false), token);
        context.MediaAttachments.Add(row);
        await context.SaveChangeAsync(token);
        await transaction.CommitAsync(token);
        return Map(row);
    }

    public async Task<bool> Handle(DetachMediaCommand command, CancellationToken token)
    {
        if (await Owned(command.Owner).Where(item => item.Id == command.AttachmentId).ExecuteDeleteAsync(token) == 0)
            throw new NotFoundRecordException("Attachment not found.");
        return true;
    }

    public async Task<bool> Handle(SetPrimaryAttachmentCommand command, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var rows = Owned(command.Owner);
        await rows.Where(item => item.IsPrimary).ExecuteUpdateAsync(update => update.SetProperty(item => item.IsPrimary, false), token);
        if (await rows.Where(item => item.Id == command.AttachmentId).ExecuteUpdateAsync(update => update.SetProperty(item => item.IsPrimary, true), token) == 0)
            throw new NotFoundRecordException("Attachment not found.");
        await transaction.CommitAsync(token);
        return true;
    }

    public async Task<bool> Handle(ReorderAttachmentsCommand command, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var rows = Owned(command.Owner);
        var ids = await rows.Select(item => item.Id).ToListAsync(token);
        if (command.AttachmentIds is null || ids.Count != command.AttachmentIds.Count || !ids.ToHashSet().SetEquals(command.AttachmentIds))
            throw new ValidationException("Supply every attachment for this owner exactly once.");
        for (int index = 0; index < command.AttachmentIds.Count; index++)
        {
            var id = command.AttachmentIds[index];
            await rows.Where(item => item.Id == id).ExecuteUpdateAsync(update => update.SetProperty(item => item.SortOrder, index), token);
        }
        await transaction.CommitAsync(token);
        return true;
    }

    public async Task<bool> Handle(DeleteMediaCommand command, CancellationToken token)
    {
        await using (var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token))
        {
            if (await context.MediaAttachments.AnyAsync(item => item.MediaAssetId == command.AssetId, token))
                throw new ValidationException("Detach all owners before deleting media.");
            if (await context.MediaAssets.Where(item => item.Id == command.AssetId)
                .ExecuteUpdateAsync(update => update.SetProperty(item => item.Status, MediaStatus.Deleted), token) == 0)
                throw new NotFoundRecordException("Media not found.");
            await transaction.CommitAsync(token);
        }
        var asset = await context.MediaAssets.AsNoTracking().SingleAsync(item => item.Id == command.AssetId, token);
        var keys = await context.MediaVariants.Where(item => item.MediaAssetId == asset.Id).Select(item => item.StorageKey).ToListAsync(token);
        foreach (var key in keys.Append(asset.StorageKey))
            storage.Delete(key);
        await context.MediaAssets.Where(item => item.Id == asset.Id).ExecuteDeleteAsync(token);
        return true;
    }
}
