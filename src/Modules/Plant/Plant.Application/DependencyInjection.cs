using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Plant.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPlantApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {

        return services;
    }
}
