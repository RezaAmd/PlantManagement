using Microsoft.EntityFrameworkCore.Design;

namespace Media.Infrastructure.Persistence;

internal sealed class MediaDbContextFactory : IDesignTimeDbContextFactory<MediaDbContext>
{
    private const string DesignConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=PlantManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

    public MediaDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? DesignConnectionString;

        DbContextOptionsBuilder<MediaDbContext> optionsBuilder = new();

        optionsBuilder.UseSqlServer(connectionString, sqlServerOptions =>
            sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "media"));

        return new MediaDbContext(optionsBuilder.Options);
    }
}
