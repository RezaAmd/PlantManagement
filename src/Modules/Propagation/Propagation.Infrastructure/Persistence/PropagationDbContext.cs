using Microsoft.EntityFrameworkCore;
using Production.Domain;
using Propagation.Application.Abstractions;
using SharedKernel.Infrastructure.Persistences;

namespace Production.Infrastructure.Persistence;

public sealed class PropagationDbContext : BaseDbContext, IPropagationDbContext
{
    public PropagationDbContext(DbContextOptions<PropagationDbContext> options)
        : base(options) { }

    public DbSet<PropagationBatchEntity> PropagationBatches => Set<PropagationBatchEntity>();
    public DbSet<PropagationStageEntity> PropagationStages => Set<PropagationStageEntity>();
    public DbSet<PropagationRecordEntity> PropagationRecords => Set<PropagationRecordEntity>();
    public DbSet<PropagationQuantityRecordEntity> PropagationQuantityRecords => Set<PropagationQuantityRecordEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(PropagationDbContext).Assembly);
        base.OnModelCreating(builder);
    }
}
