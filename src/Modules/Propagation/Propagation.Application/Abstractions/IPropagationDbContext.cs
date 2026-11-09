using Microsoft.EntityFrameworkCore;
using Production.Domain;
using SharedKernel.Application.Abstractions;

namespace Propagation.Application.Abstractions;

public interface IPropagationDbContext : IAppDbContext
{
    DbSet<PropagationBatchEntity> PropagationBatches { get; }
    DbSet<PropagationStageEntity> PropagationStages { get; }
    DbSet<PropagationRecordEntity> PropagationRecords { get; }
    DbSet<PropagationQuantityRecordEntity> PropagationQuantityRecords { get; }

}
