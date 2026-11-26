using Media.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Media.Infrastructure.Persistence.Configurations;

internal sealed class MediaAttachmentConfiguration : IEntityTypeConfiguration<MediaAttachmentEntity>
{
    public void Configure(EntityTypeBuilder<MediaAttachmentEntity> builder)
    {
        builder.ToTable("Attachments", "media");
        builder.HasOne<MediaAssetEntity>().WithMany().HasForeignKey(item => item.MediaAssetId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(item => item.OwnerType).HasMaxLength(64);
        builder.Property(item => item.Caption).HasMaxLength(500);
        builder.HasIndex(item => new { item.OwnerType, item.OwnerId, item.MediaAssetId, item.Role }).IsUnique();
        builder.HasIndex(item => new { item.OwnerType, item.OwnerId }).IsUnique().HasFilter("[IsPrimary] = 1");
    }
}
