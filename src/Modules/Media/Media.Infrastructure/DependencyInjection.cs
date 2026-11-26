using Media.Application;
using Media.Application.Abstractions;
using Media.Application.MediaAssets.Commands;
using Media.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Infrastructure;

namespace Media.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMediaModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediaApplicationServices();

        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<MediaDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlServerOptions =>
                sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "media"));
        });

        services.AddScoped<IMediaDbContext, MediaDbContext>();

        services.AddCustomMediator(typeof(AddMediaAssetCommand).Assembly);

        return services;
    }
}
