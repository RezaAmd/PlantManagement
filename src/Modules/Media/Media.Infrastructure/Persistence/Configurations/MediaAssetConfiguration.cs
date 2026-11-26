using Media.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Media.Infrastructure.Persistence.Configurations;

internal sealed class MediaAssetConfiguration : IEntityTypeConfiguration<MediaAssetEntity>
{
    public void Configure(EntityTypeBuilder<MediaAssetEntity> builder)
    {
        builder.ToTable("Assets", "media");
        builder.Property(item => item.StorageKey).HasMaxLength(32);
        builder.Property(item => item.MimeType).HasMaxLength(64);
        builder.Property(item => item.FileName).HasMaxLength(255);
        builder.Property(item => item.Checksum).HasMaxLength(64);
        builder.Property(item => item.Extension).HasMaxLength(8);
    }
}
