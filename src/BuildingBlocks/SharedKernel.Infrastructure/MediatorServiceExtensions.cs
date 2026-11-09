using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions;
using SharedKernel.Application.Mediator;
using SharedKernel.Domain.Abstractions;
using System.Reflection;

namespace SharedKernel.Infrastructure;

public static class MediatorServiceExtensions
{
    public static IServiceCollection AddCustomMediator(this IServiceCollection services,
        params Assembly[] handlerAssemblies)
    {
        services.AddScoped(sp => MediatorFactory.Create(sp));

        // auto register IRequestHandler & INotificationHandler
        foreach (var assembly in handlerAssemblies)
        {
            var handlerTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract)
                .SelectMany(t => t.GetInterfaces(), (t, i) => new { Type = t, Interface = i })
                .Where(x => x.Interface.IsGenericType &&
                       (x.Interface.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) ||
                        x.Interface.GetGenericTypeDefinition() == typeof(IRequestHandler<>) ||
                        x.Interface.GetGenericTypeDefinition() == typeof(INotificationHandler<>)))
                .ToList();

            foreach (var item in handlerTypes)
            {
                services.AddScoped(item.Interface, item.Type);
            }
        }

        return services;
    }

    public static IServiceCollection AddPipelineBehavior(
        this IServiceCollection services,
        Type behaviorType)
    {
        services.AddScoped(typeof(IPipelineBehavior<>), behaviorType);

        return services;
    }
}
