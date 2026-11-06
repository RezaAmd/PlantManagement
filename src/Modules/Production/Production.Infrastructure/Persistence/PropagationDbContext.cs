using Microsoft.EntityFrameworkCore;
using Production.Domain;
using SharedKernel.Infrastructure.Persistences;

namespace Production.Infrastructure.Persistence;

internal sealed class PropagationDbContext : BaseDbContext
{
    public PropagationDbContext(DbContextOptions<PropagationDbContext> options)
        : base(options) { }

    public DbSet<PropagationBatchEntity> PropagationBatches => Set<PropagationBatchEntity>();

    public DbSet<PropagationStageEntity> PropagationStages => Set<PropagationStageEntity>();

    public DbSet<PropagationRecordEntity> propagationRecords => Set<PropagationRecordEntity>();
}
