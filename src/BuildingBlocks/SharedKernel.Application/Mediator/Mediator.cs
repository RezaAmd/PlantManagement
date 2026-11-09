using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions;
using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Primitives;
using System.Collections.Concurrent;

namespace SharedKernel.Application.Mediator;

internal sealed class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IEnumerable<IPipelineBehavior> _globalBehaviors;

    private static readonly ConcurrentDictionary<Type, Func<object, CancellationToken, Task>> _handlerCache = new();

    internal Mediator(IServiceProvider serviceProvider, IEnumerable<IPipelineBehavior> globalBehaviors)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _globalBehaviors = globalBehaviors ?? throw new ArgumentNullException(nameof(globalBehaviors));
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();

        var handlerInterface = typeof(IRequestHandler<,>)
            .MakeGenericType(requestType, typeof(TResponse));

        var handler = _serviceProvider.GetService(handlerInterface)
            ?? throw new InvalidOperationException(
                $"Handler not found for {requestType.Name}");

        Func<CancellationToken, Task<TResponse>> handlerDelegate =
            ct => (Task<TResponse>)handlerInterface
                .GetMethod("Handle")!
                .Invoke(handler, new object[] { request, ct })!;

        var behaviors = _serviceProvider.GetServices<IPipelineBehavior<TResponse>>()
            .Concat(_globalBehaviors.Cast<IPipelineBehavior<TResponse>>())
            .Reverse()
            .ToList();

        Func<CancellationToken, Task<TResponse>> pipeline = handlerDelegate;

        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            pipeline = ct => behavior.Handle((dynamic)request, next, ct);
        }

        return await pipeline(cancellationToken);
    }

    public async Task Publish(INotification notification, CancellationToken cancellationToken = default)
    {
        if (notification == null) throw new ArgumentNullException(nameof(notification));

        var notificationType = notification.GetType();
        var handlerType = typeof(INotificationHandler<>).MakeGenericType(notificationType);

        var handlers = _serviceProvider.GetServices(handlerType);
        if (handlers == null) return;

        foreach (var handler in handlers)
        {
            if (handler == null) continue;

            var handleMethod = handler.GetType().GetMethod("Handle",
                new[] { notificationType, typeof(CancellationToken) });

            if (handleMethod == null) continue;

            var parameters = new object[] { notification, cancellationToken };
            var task = (Task)handleMethod.Invoke(handler, parameters)!;
            await task;
        }
    }
}
