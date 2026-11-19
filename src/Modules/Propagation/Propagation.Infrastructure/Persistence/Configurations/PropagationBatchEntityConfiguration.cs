using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Production.Domain;

namespace Production.Infrastructure.Persistence.Configurations;

internal sealed class PropagationBatchEntityConfiguration : IEntityTypeConfiguration<PropagationBatchEntity>
{
    public void Configure(EntityTypeBuilder<PropagationBatchEntity> builder)
    {
        builder.ToTable("Batches", "propagation");

        builder.HasKey(batch => batch.Id);

        builder.Property(batch => batch.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(batch => batch.Method)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(batch => batch.Description)
            .HasMaxLength(2_000);

        builder.Property(batch => batch.CreatedAt)
            .IsRequired();

        builder.Property(batch => batch.ParentPlantSnapshot)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.HasMany(batch => batch.Stages)
            .WithOne()
            .HasForeignKey(stage => stage.BatchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
