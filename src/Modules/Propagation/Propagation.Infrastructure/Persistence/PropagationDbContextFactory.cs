using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Production.Infrastructure.Persistence;

public sealed class PropagationDbContextFactory : IDesignTimeDbContextFactory<PropagationDbContext>
{
    private const string DesignConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=PlantManagement;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

    public PropagationDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? DesignConnectionString;

        DbContextOptionsBuilder<PropagationDbContext> optionsBuilder = new();
        optionsBuilder.UseSqlServer(connectionString, sqlServerOptions =>
            sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", "propagation"));

        return new PropagationDbContext(optionsBuilder.Options);
    }
}
