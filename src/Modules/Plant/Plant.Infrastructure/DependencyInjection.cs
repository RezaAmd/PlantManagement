using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Plant.Application;
using Plant.Application.Abstractions;
using Plant.Application.Plants.Commands.Add;
using Plant.Infrastructure.Persistence;
using SharedKernel.Infrastructure;

namespace Plant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlantModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPlantApplicationServices(configuration);

        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PlantDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlServerOptions =>
                sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "plant"));
        });

        services.AddScoped<IPlantDbContext, PlantDbContext>();

        services.AddCustomMediator(typeof(AddPlantCommand).Assembly);

        return services;
    }

    public static async Task MigratePlantDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        PlantDbContext context = scope.ServiceProvider.GetRequiredService<PlantDbContext>();

        await context.Database.MigrateAsync(cancellationToken);
    }
}
