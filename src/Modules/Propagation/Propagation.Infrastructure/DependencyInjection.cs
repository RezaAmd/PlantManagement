using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Production.Infrastructure.Persistence;
using Propagation.Application.Abstractions;
using Propagation.Application.PropagationBatches.Commands.Add;
using SharedKernel.Infrastructure;

namespace Production.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPropagationModule(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PropagationDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlServerOptions =>
                sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "propagation"));
        });

        services.AddScoped<IPropagationDbContext, PropagationDbContext>();

        services.AddCustomMediator(typeof(AddPropagationBatchesCommand).Assembly);

        return services;
    }

    public static async Task MigratePropagationDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        PropagationDbContext context = scope.ServiceProvider.GetRequiredService<PropagationDbContext>();

        await context.Database.MigrateAsync(cancellationToken);
    }
}
