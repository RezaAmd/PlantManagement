using SharedKernel.Domain.Primitives;

namespace SharedKernel.Application.Abstractions;

public interface IPipelineBehavior<TResponse>
{
    Task<TResponse> Handle<TRequest>(TRequest request, Func<CancellationToken, Task<TResponse>> next, CancellationToken cancellationToken)
        where TRequest : class;
}

public interface IPipelineBehavior : IPipelineBehavior<Unit> { }
