using Media.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Plant.Application.Plants.Mappers;
using Plant.Contract.Plants.Models;

namespace Plant.Application.Plants.Queries.GetPlantList;

internal sealed class GetPlantListQueryHandler(
    IPlantDbContext plantDbContext,
    IMediaService mediaService,
    ILogger<GetPlantListQueryHandler> logger
    ) : IRequestHandler<GetPlantListQuery, IEnumerable<PlantDto>>
{
    public async Task<IEnumerable<PlantDto>> Handle(GetPlantListQuery request, CancellationToken cancellationToken)
    {
        var plants = await plantDbContext.Plants.AsNoTracking()
            .Where(x => x.DeletedAt == null)
            .ToListAsync(cancellationToken);

        var mapper = new PlantMapper();

        var dtos = plants.Select(mapper.ToDto).ToList();

        if (dtos.Count == 0)
            return dtos;

        try
        {
            var ids = dtos.Select(plant => plant.Id).ToList();
            var summaries = await mediaService.GetPrimaryMediaAsync("Plant", ids, cancellationToken);
            var images = summaries
                .Where(summary => summary.IsImage && summary.HasThumbnail)
                .GroupBy(summary => summary.OwnerId)
                .ToDictionary(group => group.Key, group => group.First());

            foreach (var dto in dtos)
            {
                if (!images.TryGetValue(dto.Id, out var image))
                    continue;

                dto.Image = new PlantImageDto
                {
                    MediaAssetId = image.AssetId,
                    ThumbnailUrl = $"/v1/plants/{dto.Id}/image",
                    AltText = dto.Name
                };
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // A media outage must not hide the plant collection; cards fall back to a placeholder.
            logger.LogWarning(exception, "Could not load primary media for the plant list.");
        }

        return dtos;
    }
}
