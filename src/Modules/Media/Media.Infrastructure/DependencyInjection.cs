using Media.Application;
using Media.Application.Abstractions;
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

        services.AddSingleton(MediaSettings.From(configuration.GetSection("Media")));
        services.AddSingleton<ITemporaryMediaPolicy, MediaTemporaryUploadPolicy>();
        services.AddScoped<IMediaStorageService, LocalMediaStorage>();
        services.AddCustomMediator(typeof(IMediaDbContext).Assembly);

        return services;
    }

    public static async Task MigrateMediaDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<MediaDbContext>().Database.MigrateAsync(cancellationToken);
    }
}
