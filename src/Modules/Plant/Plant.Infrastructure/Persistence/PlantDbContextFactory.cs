using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Plant.Infrastructure.Persistence;

public sealed class PlantDbContextFactory : IDesignTimeDbContextFactory<PlantDbContext>
{
    private const string DesignConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=PlantManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

    public PlantDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? DesignConnectionString;

        DbContextOptionsBuilder<PlantDbContext> optionsBuilder = new();
        optionsBuilder.UseSqlServer(connectionString, sqlServerOptions =>
            sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "plant"));

        return new PlantDbContext(optionsBuilder.Options);
    }
}
