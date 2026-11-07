using AnyResults.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using SharedKernel.Application.Abstractions;

namespace SharedKernel.Infrastructure.Persistences;

public abstract class BaseDbContext : DbContext, IAppDbContext
{
    protected BaseDbContext(DbContextOptions options) : base(options) { }


    public override DbSet<TEntity> Set<TEntity>() where TEntity : class
        => base.Set<TEntity>();

    public override EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class
    => base.Entry(entity);

    public async Task<IDbContextTransaction> BeginTransactionAsync()
        => await Database.BeginTransactionAsync();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

    public async Task<Result<int>> SaveChangeAsync(CancellationToken cancellationToken = default)
    {
        int result = await SaveChangesAsync(cancellationToken);

        if (result > 0)
            return Result.Ok(result);

        return Result.Fail();
    }
}
