using Microsoft.EntityFrameworkCore;
using Plant.Application.Abstractions;
using Plant.Domain;
using SharedKernel.Infrastructure.Persistences;

namespace Plant.Infrastructure.Persistence;

internal sealed class PlantDbContext : BaseDbContext, IPlantDbContext
{
    public PlantDbContext(DbContextOptions<PlantDbContext> options)
    : base(options) { }

    public DbSet<PlantEntity> Plants => Set<PlantEntity>();
}
