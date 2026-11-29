using Media.Application.Abstractions;
using Media.Domain.Entities;
using SharedKernel.Infrastructure.Persistences;

namespace Media.Infrastructure.Persistence;

internal sealed class MediaDbContext(DbContextOptions<MediaDbContext> options)
    : BaseDbContext(options), IMediaDbContext
{
    public DbSet<MediaAssetEntity> MediaAssets => Set<MediaAssetEntity>();
    public DbSet<MediaVariantEntity> MediaVariants => Set<MediaVariantEntity>();
    public DbSet<MediaAttachmentEntity> MediaAttachments => Set<MediaAttachmentEntity>();
    public DbSet<MediaTemporaryUploadEntity> MediaTemporaryUploads => Set<MediaTemporaryUploadEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(MediaDbContext).Assembly);
        base.OnModelCreating(builder);
    }
}
