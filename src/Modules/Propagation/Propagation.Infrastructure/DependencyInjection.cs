using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Production.Infrastructure.Persistence;

namespace Production.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPropagationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        //string? connectionString = configuration.GetConnectionString("DefaultConnection");
        //ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PropagationDbContext>(options =>
        {
            //options.UseSqlServer(connectionString);
            options.UseInMemoryDatabase("propagation-module");
        });

        return services;
    }
}
