using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plant.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Plant.Infrastructure.Persistence.Configurations;

internal sealed class PlantObservationEntityConfiguration : IEntityTypeConfiguration<PlantObservationEntity>
{
    public void Configure(EntityTypeBuilder<PlantObservationEntity> builder)
    {
        // Table Name
        builder.ToTable("PlantObservations", "plant");

        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.PlantId)
            .IsRequired();

        builder.Property(x => x.Note)
            .IsRequired()
            .HasMaxLength(1000); // Adjust length based on requirements

        builder.Property(x => x.Value)
            .HasPrecision(18, 4); // Standard precision for financial/measurement decimal values

        builder.Property(x => x.Unit)
            .HasMaxLength(50);

        builder.Property(x => x.ObservedAt)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Plant)
            .WithMany(p => p.Observations)
            .HasForeignKey(x => x.PlantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
