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

        //string? connectionString = configuration.GetConnectionString("DefaultConnection");
        //ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PlantDbContext>(options =>
        {
            //options.UseSqlServer(connectionString);

            options.UseInMemoryDatabase("plant-module");
        });

        services.AddScoped<IPlantDbContext, PlantDbContext>();

        services.AddCustomMediator(typeof(AddPlantCommand).Assembly);

        return services;
    }
}
