using FluentValidation;
using Media.Application.Abstractions;
using Media.Contract;
using Microsoft.Extensions.Logging;
using SharedKernel.Application.Exceptions;
using SharedKernel.Domain.Abstractions;
using System.Data;

namespace Media.Application;

internal sealed class TemporaryMediaHandlers(
    IMediaDbContext context,
    IMediaStorageService storage,
    ITemporaryMediaPolicy policy,
    ILogger<TemporaryMediaHandlers> logger) :
    IRequestHandler<UploadTemporaryMediaCommand, TemporaryMediaDto>,
    IRequestHandler<GetTemporaryMediaQuery, TemporaryMediaDto>,
    IRequestHandler<DeleteTemporaryMediaCommand, bool>,
    IRequestHandler<FinalizeTemporaryMediaCommand, AttachmentDto>,
    IRequestHandler<CleanupExpiredTemporaryMediaCommand, int>,
    IRequestHandler<GetPrimaryMediaQuery, IReadOnlyList<OwnerMediaSummaryDto>>
{
    private static void ValidateOwnerType(string ownerType)
    {
        if (string.IsNullOrWhiteSpace(ownerType) || ownerType.Length > 64 || !ownerType.All(char.IsAsciiLetterOrDigit))
            throw new ValidationException("Invalid media owner type.");
    }

    private static void ValidateUploader(Guid uploaderId)
    {
        if (uploaderId == Guid.Empty)
            throw new ValidationException("An upload session is required.");
    }

    private static MediaAttachmentEntity CreateAttachment(Guid assetId, AttachmentRequest request)
    {
        if (request is null || request.Owner is null || request.Owner.OwnerId == Guid.Empty
            || string.IsNullOrWhiteSpace(request.Owner.OwnerType) || request.Owner.OwnerType.Length > 64
            || !request.Owner.OwnerType.All(char.IsAsciiLetterOrDigit))
            throw new ValidationException("Invalid media owner.");
        if (!Enum.IsDefined(request.Role) || request.SortOrder < 0 || request.Caption?.Length > 500)
            throw new ValidationException("Invalid attachment role, order or caption.");
        return MediaAttachmentEntity.Create(assetId, request.Owner.OwnerType, request.Owner.OwnerId,
            request.Role, request.SortOrder, request.IsPrimary, request.Caption);
    }

    private static AttachmentDto Map(MediaAttachmentEntity row) => new(row.Id, row.MediaAssetId,
        new(row.OwnerType, row.OwnerId), row.Role, row.Caption, row.SortOrder, row.IsPrimary);

    private static TemporaryMediaDto Map(MediaAssetEntity asset, MediaTemporaryUploadEntity temporary,
        IEnumerable<MediaVariantEntity> variants) =>
        new(asset.Id, asset.FileName, asset.MimeType, asset.FileSize, asset.Width, asset.Height,
            DateTimeOffset.FromUnixTimeSeconds(temporary.CreatedAt),
            DateTimeOffset.FromUnixTimeMilliseconds(temporary.ExpiresAt),
            variants.OrderBy(item => item.VariantType).Select(item => new VariantDto(item.VariantType,
                item.MimeType, item.Width, item.Height, item.FileSize)).ToList());

    private async Task<MediaAssetEntity> GetReadyAsset(Guid assetId, CancellationToken token) =>
        await context.MediaAssets.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == assetId && item.Status == MediaStatus.Ready, token)
        ?? throw new NotFoundRecordException("Media not found.");

    private async Task<(MediaAssetEntity Asset, MediaTemporaryUploadEntity Temporary)> GetOwnedTemporary(
        Guid assetId, Guid uploaderId, CancellationToken token)
    {
        ValidateUploader(uploaderId);
        var asset = await GetReadyAsset(assetId, token);
        var temporary = await context.MediaTemporaryUploads.AsNoTracking()
            .SingleOrDefaultAsync(item => item.MediaAssetId == assetId, token)
            ?? throw new NotFoundRecordException("Temporary media not found.");
        if (temporary.UploaderId != uploaderId)
            throw new UnauthorizedAccessException("The temporary media belongs to another upload session.");
        if (temporary.ExpiresAt <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
            throw new ValidationException("The temporary media has expired.");
        return (asset, temporary);
    }

    public async Task<TemporaryMediaDto> Handle(UploadTemporaryMediaCommand command, CancellationToken token)
    {
        var request = command.Request;
        ValidateUploader(request.UploaderId);
        if (request.Content?.CanRead != true)
            throw new ValidationException("Invalid upload stream.");
        var lifetime = request.Lifetime ?? policy.Lifetime;
        if (lifetime <= TimeSpan.Zero || lifetime > policy.Lifetime)
            throw new ValidationException("Invalid temporary upload lifetime.");

        var stored = await storage.StoreAsync(
            new UploadMediaRequest(request.Content, request.FileName, request.ContentType), token);
        var asset = stored.Asset;
        asset.Status = MediaStatus.Ready;
        var temporary = MediaTemporaryUploadEntity.Create(asset.Id, request.UploaderId, DateTimeOffset.UtcNow.Add(lifetime));
        context.MediaAssets.Add(asset);
        context.MediaVariants.AddRange(stored.Variants);
        context.MediaTemporaryUploads.Add(temporary);
        try
        {
            await context.SaveChangeAsync(token);
        }
        catch
        {
            foreach (var variant in stored.Variants)
                context.Entry(variant).State = EntityState.Detached;
            context.Entry(temporary).State = EntityState.Detached;
            context.Entry(asset).State = EntityState.Detached;
            if (!await context.MediaAssets.AsNoTracking().AnyAsync(item => item.Id == asset.Id, CancellationToken.None))
                foreach (var key in stored.Variants.Select(item => item.StorageKey).Append(asset.StorageKey))
                    storage.Delete(key);
            throw;
        }
        return Map(asset, temporary, stored.Variants);
    }

    public async Task<TemporaryMediaDto> Handle(GetTemporaryMediaQuery query, CancellationToken token)
    {
        var (asset, temporary) = await GetOwnedTemporary(query.AssetId, query.UploaderId, token);
        var variants = await context.MediaVariants.AsNoTracking()
            .Where(item => item.MediaAssetId == asset.Id).ToListAsync(token);
        return Map(asset, temporary, variants);
    }

    public async Task<bool> Handle(DeleteTemporaryMediaCommand command, CancellationToken token)
    {
        ValidateUploader(command.UploaderId);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var temporary = await context.MediaTemporaryUploads
            .SingleOrDefaultAsync(item => item.MediaAssetId == command.AssetId, token)
            ?? throw new NotFoundRecordException("Temporary media not found.");
        if (temporary.UploaderId != command.UploaderId)
            throw new UnauthorizedAccessException("The temporary media belongs to another upload session.");
        if (await context.MediaAttachments.AnyAsync(item => item.MediaAssetId == command.AssetId, token))
            throw new ValidationException("Attached media cannot be deleted as a temporary upload.");

        var keys = await context.MediaVariants.Where(item => item.MediaAssetId == command.AssetId)
            .Select(item => item.StorageKey).ToListAsync(token);
        var assetKey = await context.MediaAssets.Where(item => item.Id == command.AssetId)
            .Select(item => item.StorageKey).SingleAsync(token);
        await context.MediaAssets.Where(item => item.Id == command.AssetId).ExecuteDeleteAsync(token);
        await transaction.CommitAsync(token);
        foreach (var key in keys.Append(assetKey))
        {
            try
            {
                storage.Delete(key);
            }
            catch (FileNotFoundException)
            {
            }
        }
        return true;
    }

    public async Task<AttachmentDto> Handle(FinalizeTemporaryMediaCommand command, CancellationToken token)
    {
        ValidateUploader(command.UploaderId);
        var row = CreateAttachment(command.AssetId, command.Request);
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var asset = await context.MediaAssets.SingleOrDefaultAsync(item => item.Id == command.AssetId, token)
            ?? throw new NotFoundRecordException("Media not found.");
        if (asset.Status != MediaStatus.Ready)
            throw new ValidationException("Media is not ready.");
        var temporary = await context.MediaTemporaryUploads
            .SingleOrDefaultAsync(item => item.MediaAssetId == command.AssetId, token)
            ?? throw new ValidationException("The media is not a pending temporary upload.");
        if (temporary.UploaderId != command.UploaderId)
            throw new UnauthorizedAccessException("The temporary media belongs to another upload session.");
        if (temporary.ExpiresAt <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
            throw new ValidationException("The temporary media has expired.");
        if (!asset.MimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Only image assets can be finalized as a plant image.");
        if (!await context.MediaVariants.AnyAsync(item => item.MediaAssetId == asset.Id
                && item.VariantType == MediaVariantType.Thumbnail, token))
            throw new ValidationException("The image does not have a thumbnail variant.");
        if (await context.MediaAttachments.AnyAsync(item => item.MediaAssetId == asset.Id, token))
            throw new ValidationException("The media is already attached.");
        if (await context.MediaAttachments.AnyAsync(item => item.OwnerType == row.OwnerType
                && item.OwnerId == row.OwnerId && item.Role == row.Role, token))
            throw new ValidationException("Duplicate attachment.");
        if (row.IsPrimary)
            await context.MediaAttachments.Where(item => item.OwnerType == row.OwnerType
                    && item.OwnerId == row.OwnerId && item.IsPrimary)
                .ExecuteUpdateAsync(update => update.SetProperty(item => item.IsPrimary, false), token);

        context.MediaAttachments.Add(row);
        context.MediaTemporaryUploads.Remove(temporary);
        await context.SaveChangeAsync(token);
        await transaction.CommitAsync(token);
        return Map(row);
    }

    public async Task<int> Handle(CleanupExpiredTemporaryMediaCommand command, CancellationToken token)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var candidates = await context.MediaTemporaryUploads.AsNoTracking()
            .Where(item => item.ExpiresAt < now
                && !context.MediaAttachments.Any(attachment => attachment.MediaAssetId == item.MediaAssetId))
            .OrderBy(item => item.ExpiresAt)
            .Take(100)
            .Select(item => item.MediaAssetId)
            .ToListAsync(token);

        var deleted = 0;
        foreach (var assetId in candidates)
        {
            token.ThrowIfCancellationRequested();
            try
            {
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
                var stillExpired = await context.MediaTemporaryUploads.AnyAsync(item =>
                    item.MediaAssetId == assetId && item.ExpiresAt < now, token);
                if (!stillExpired || await context.MediaAttachments.AnyAsync(item => item.MediaAssetId == assetId, token))
                {
                    await transaction.RollbackAsync(token);
                    continue;
                }
                var keys = await context.MediaVariants.Where(item => item.MediaAssetId == assetId)
                    .Select(item => item.StorageKey).ToListAsync(token);
                var assetKey = await context.MediaAssets.Where(item => item.Id == assetId)
                    .Select(item => item.StorageKey).SingleAsync(token);
                await context.MediaAssets.Where(item => item.Id == assetId).ExecuteDeleteAsync(token);
                await transaction.CommitAsync(token);
                foreach (var key in keys.Append(assetKey))
                {
                    try
                    {
                        storage.Delete(key);
                    }
                    catch (FileNotFoundException)
                    {
                    }
                    catch (IOException exception)
                    {
                        logger.LogWarning(exception, "Could not remove storage file {Key} for expired media {AssetId}.", key, assetId);
                    }
                }
                deleted++;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(exception, "Could not clean up expired temporary media {AssetId}.", assetId);
            }
        }
        return deleted;
    }

    public async Task<IReadOnlyList<OwnerMediaSummaryDto>> Handle(GetPrimaryMediaQuery query, CancellationToken token)
    {
        ValidateOwnerType(query.OwnerType);
        if (query.OwnerIds is null || query.OwnerIds.Count == 0)
            return [];
        var ids = query.OwnerIds.Where(id => id != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0)
            return [];
        return await (from attachment in context.MediaAttachments.AsNoTracking()
                      join asset in context.MediaAssets.AsNoTracking() on attachment.MediaAssetId equals asset.Id
                      where attachment.OwnerType == query.OwnerType && ids.Contains(attachment.OwnerId)
                          && attachment.IsPrimary && asset.Status == MediaStatus.Ready
                      select new OwnerMediaSummaryDto(
                          attachment.OwnerId,
                          attachment.Id,
                          asset.Id,
                          attachment.Role,
                          attachment.Caption,
                          asset.MimeType,
                          asset.Width,
                          asset.Height,
                          asset.MimeType.StartsWith("image/"),
                          context.MediaVariants.Any(variant => variant.MediaAssetId == asset.Id
                              && variant.VariantType == MediaVariantType.Thumbnail)))
            .ToListAsync(token);
    }
}
