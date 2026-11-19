using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Production.Domain;

namespace Production.Infrastructure.Persistence.Configurations;

internal sealed class PropagationStageEntityConfiguration : IEntityTypeConfiguration<PropagationStageEntity>
{
    public void Configure(EntityTypeBuilder<PropagationStageEntity> builder)
    {
        builder.ToTable("Stages", "propagation");

        builder.HasKey(stage => stage.Id);

        builder.Property(stage => stage.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(stage => stage.Description)
            .HasMaxLength(2_000);

        builder.Property(stage => stage.CreatedAt)
            .IsRequired();

        builder.HasIndex(stage => stage.BatchId);

        builder.HasMany(stage => stage.Records)
            .WithOne()
            .HasForeignKey(record => record.StageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
