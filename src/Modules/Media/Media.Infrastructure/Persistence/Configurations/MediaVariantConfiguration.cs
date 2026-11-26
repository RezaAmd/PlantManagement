using Media.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Media.Infrastructure.Persistence.Configurations;

internal sealed class MediaVariantConfiguration : IEntityTypeConfiguration<MediaVariantEntity>
{
    public void Configure(EntityTypeBuilder<MediaVariantEntity> builder)
    {
        builder.ToTable("Variants", "media");
        builder.Property(item => item.StorageKey).HasMaxLength(32);
        builder.Property(item => item.MimeType).HasMaxLength(64);
        builder.HasOne<MediaAssetEntity>().WithMany().HasForeignKey(item => item.MediaAssetId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(item => new { item.MediaAssetId, item.VariantType }).IsUnique();
    }
}
