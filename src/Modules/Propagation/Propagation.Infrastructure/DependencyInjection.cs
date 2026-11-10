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
        //string? connectionString = configuration.GetConnectionString("DefaultConnection");
        //ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PropagationDbContext>(options =>
        {
            //options.UseSqlServer(connectionString);
            options.UseInMemoryDatabase("propagation-module");
        });

        services.AddScoped<IPropagationDbContext, PropagationDbContext>();

        services.AddCustomMediator(typeof(AddPropagationBatchesCommand).Assembly);

        return services;
    }
}
