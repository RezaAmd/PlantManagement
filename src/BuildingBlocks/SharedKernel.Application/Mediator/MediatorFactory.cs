using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions;

namespace SharedKernel.Application.Mediator;

public static class MediatorFactory
{
    public static IMediator Create(IServiceProvider serviceProvider)
    {
        var behaviors = serviceProvider.GetServices<IPipelineBehavior>();
        return new Mediator(serviceProvider, behaviors);
    }
}

