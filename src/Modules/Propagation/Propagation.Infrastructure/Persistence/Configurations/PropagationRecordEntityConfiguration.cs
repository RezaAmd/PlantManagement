using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Production.Domain;

namespace Production.Infrastructure.Persistence.Configurations;

internal sealed class PropagationRecordEntityConfiguration : IEntityTypeConfiguration<PropagationRecordEntity>
{
    public void Configure(EntityTypeBuilder<PropagationRecordEntity> builder)
    {
        builder.ToTable("Records", "propagation");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.Type)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(record => record.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(record => record.Description)
            .HasMaxLength(2_000);

        builder.Property(record => record.CreatedAt)
            .IsRequired();

        builder.HasIndex(record => record.StageId);
    }
}
