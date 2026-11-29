using SharedKernel.Application.Abstractions;

namespace Media.Application.Abstractions;

public interface IMediaDbContext : IAppDbContext
{
    DbSet<MediaAssetEntity> MediaAssets { get; }
    DbSet<MediaVariantEntity> MediaVariants { get; }
    DbSet<MediaAttachmentEntity> MediaAttachments { get; }
    DbSet<MediaTemporaryUploadEntity> MediaTemporaryUploads { get; }
}
