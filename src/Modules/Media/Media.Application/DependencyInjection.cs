using Microsoft.Extensions.DependencyInjection;

namespace Media.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddMediaApplicationServices(this IServiceCollection services)
    {

        return services.AddScoped<Media.Contract.IMediaService, MediaService>();
    }
}
