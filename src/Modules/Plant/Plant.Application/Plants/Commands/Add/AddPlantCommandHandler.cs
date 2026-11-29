using FluentValidation;
using Media.Contract;
using Media.Contract.Enums;
using Microsoft.Extensions.Logging;
using Plant.Domain;

namespace Plant.Application.Plants.Commands.Add;

internal sealed class AddPlantCommandHandler(
    IPlantDbContext context,
    IMediaService mediaService,
    ILogger<AddPlantCommandHandler> logger
    ) : IRequestHandler<AddPlantCommand, Result>
{
    public async Task<Result> Handle(AddPlantCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var scientificName = request.ScientificName?.Trim() ?? string.Empty;
        if (name.Length is 0 or > 200 || scientificName.Length is 0 or > 200)
            throw new ValidationException("نام گیاه و نام علمی الزامی است و نباید بیش از ۲۰۰ نویسه باشد.");

        var mediaAssetId = request.MediaAssetId;
        Guid? uploaderId = null;
        if (mediaAssetId is Guid candidateAssetId)
        {
            if (request.UploaderId is not Guid uploader || uploader == Guid.Empty)
                throw new ValidationException("نشست بارگذاری تصویر معتبر نیست.");
            uploaderId = uploader;

            var temporary = await mediaService.GetTemporaryMediaAsync(candidateAssetId, uploader, cancellationToken);
            if (!temporary.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
                || !temporary.Variants.Any(variant => variant.Type == MediaVariantType.Thumbnail))
                throw new ValidationException("فایل انتخاب‌شده تصویر معتبر با نسخه بندانگشتی نیست.");
        }

        var plant = PlantEntity.Create(
            name: name,
            scientificName: scientificName);

        plant.Description = request.Description;

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        AttachmentDto? attachment = null;
        try
        {
            await context.Plants.AddAsync(plant, cancellationToken: cancellationToken);
            var saveResult = await context.SaveChangeAsync(cancellationToken);
            if (!saveResult.IsSuccess)
                throw new InvalidOperationException("ذخیره گیاه انجام نشد.");

            if (mediaAssetId is Guid assetId && uploaderId is Guid uploader)
            {
                attachment = await mediaService.FinalizeTemporaryMediaAsync(
                    assetId,
                    uploader,
                    new AttachmentRequest(
                        new MediaOwner("Plant", plant.Id),
                        MediaAttachmentRole.Primary,
                        Caption: name,
                        SortOrder: 0,
                        IsPrimary: true),
                    cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return Result.Ok();
        }
        catch
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            catch (Exception rollbackException)
            {
                logger.LogWarning(rollbackException, "Could not roll back plant creation for {PlantId}.", plant.Id);
            }

            if (attachment is not null)
                await TryRollbackAttachment(attachment, mediaAssetId!.Value);

            throw;
        }
    }

    private async Task TryRollbackAttachment(AttachmentDto attachment, Guid assetId)
    {
        try
        {
            await mediaService.DetachMediaAsync(attachment.Owner, attachment.Id, CancellationToken.None);
            await mediaService.DeleteMediaAsync(assetId, CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception,
                "Plant creation failed after media {AssetId} was finalized; manual media cleanup may be required.", assetId);
        }
    }
}
