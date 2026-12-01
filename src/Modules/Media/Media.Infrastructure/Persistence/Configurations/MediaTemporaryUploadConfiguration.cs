using Media.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Media.Infrastructure.Persistence.Configurations;

internal sealed class MediaTemporaryUploadConfiguration : IEntityTypeConfiguration<MediaTemporaryUploadEntity>
{
    public void Configure(EntityTypeBuilder<MediaTemporaryUploadEntity> builder)
    {
        builder.ToTable("TemporaryUploads", "media");
        builder.HasKey(item => item.MediaAssetId);
        builder.HasOne<MediaAssetEntity>().WithMany().HasForeignKey(item => item.MediaAssetId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(item => item.ExpiresAt);
        builder.HasIndex(item => new { item.MediaAssetId, item.ExpiresAt });
    }
}
