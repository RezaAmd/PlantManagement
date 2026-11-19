using Microsoft.EntityFrameworkCore;
using Plant.Application.Abstractions;
using Plant.Domain;
using SharedKernel.Infrastructure.Persistences;

namespace Plant.Infrastructure.Persistence;

public sealed class PlantDbContext : BaseDbContext, IPlantDbContext
{
    public PlantDbContext(DbContextOptions<PlantDbContext> options)
    : base(options) { }

    public DbSet<PlantEntity> Plants => Set<PlantEntity>();
    public DbSet<PlantObservationEntity> PlantObservations => Set<PlantObservationEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(PlantDbContext).Assembly);
        base.OnModelCreating(builder);
    }
}
