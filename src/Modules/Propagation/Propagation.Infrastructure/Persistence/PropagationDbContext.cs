using Microsoft.EntityFrameworkCore;
using Production.Domain;
using Propagation.Application.Abstractions;
using SharedKernel.Infrastructure.Persistences;

namespace Production.Infrastructure.Persistence;

internal sealed class PropagationDbContext : BaseDbContext, IPropagationDbContext
{
    public PropagationDbContext(DbContextOptions<PropagationDbContext> options)
        : base(options) { }

    public DbSet<PropagationBatchEntity> PropagationBatches => Set<PropagationBatchEntity>();
    public DbSet<PropagationStageEntity> PropagationStages => Set<PropagationStageEntity>();
    public DbSet<PropagationRecordEntity> PropagationRecords => Set<PropagationRecordEntity>();
    public DbSet<PropagationQuantityRecordEntity> PropagationQuantityRecords => Set<PropagationQuantityRecordEntity>();
}
