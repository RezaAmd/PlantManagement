using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plant.Domain;

namespace Plant.Infrastructure.Persistence.Configurations;

internal sealed class PlantEntityConfiguration : IEntityTypeConfiguration<PlantEntity>
{
    public void Configure(EntityTypeBuilder<PlantEntity> builder)
    {
        builder.ToTable("Plants", "plant");

        builder.HasKey(plant => plant.Id);

        builder.Property(plant => plant.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(plant => plant.ScientificName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(plant => plant.Description)
            .HasMaxLength(2_000);

        builder.Property(plant => plant.CreatedAt)
            .IsRequired();
    }
}
