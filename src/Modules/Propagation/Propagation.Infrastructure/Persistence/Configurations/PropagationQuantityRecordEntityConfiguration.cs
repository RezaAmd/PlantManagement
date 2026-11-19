using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Production.Domain;

namespace Production.Infrastructure.Persistence.Configurations;

internal sealed class PropagationQuantityRecordEntityConfiguration
    : IEntityTypeConfiguration<PropagationQuantityRecordEntity>
{
    public void Configure(EntityTypeBuilder<PropagationQuantityRecordEntity> builder)
    {
        builder.ToTable("QuantityRecords", "propagation");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.Type)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(record => record.Quantity)
            .IsRequired();

        builder.Property(record => record.Description)
            .HasMaxLength(2_000);

        builder.Property(record => record.CreatedAt)
            .IsRequired();

        builder.HasIndex(record => new { record.BatchId, record.StageId });

        builder.HasOne<PropagationBatchEntity>()
            .WithMany()
            .HasForeignKey(record => record.BatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<PropagationStageEntity>()
            .WithMany()
            .HasForeignKey(record => record.StageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
