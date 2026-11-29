using Media.Contract;
using Microsoft.EntityFrameworkCore;
using Plant.Application.Abstractions;
using Plant.Contract.Plants.Models;
using SharedKernel.Application.Exceptions;

namespace Plant.Application.Plants.Queries.GetPlantImage;

internal sealed class GetPlantImageQueryHandler(
    IPlantDbContext plantDbContext,
    IMediaService mediaService
    ) : IRequestHandler<GetPlantImageQuery, PlantImageDto?>
{
    public async Task<PlantImageDto?> Handle(GetPlantImageQuery request, CancellationToken cancellationToken)
    {
        if (request.PlantId == Guid.Empty)
            throw new NotFoundRecordException("گیاه مورد نظر یافت نشد.");

        var plant = await plantDbContext.Plants.AsNoTracking()
            .Where(item => item.Id == request.PlantId)
            .Select(item => new { item.Id, item.Name })
            .SingleOrDefaultAsync(cancellationToken);
        if (plant is null)
            throw new NotFoundRecordException("گیاه مورد نظر یافت نشد.");

        var summaries = await mediaService.GetPrimaryMediaAsync("Plant", [plant.Id], cancellationToken);
        var image = summaries.FirstOrDefault(summary => summary.IsImage && summary.HasThumbnail);
        if (image is null)
            return null;

        return new PlantImageDto
        {
            MediaAssetId = image.AssetId,
            ThumbnailUrl = $"/v1/plants/{plant.Id}/image",
            AltText = plant.Name
        };
    }
}
