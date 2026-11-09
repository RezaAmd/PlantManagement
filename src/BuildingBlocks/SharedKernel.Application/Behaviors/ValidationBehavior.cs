using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions;

namespace SharedKernel.Application.Behaviors;

public sealed class ValidationBehavior<TResponse> : IPipelineBehavior<TResponse>
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationBehavior(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task<TResponse> Handle<TRequest>(TRequest request, Func<CancellationToken, Task<TResponse>> next, CancellationToken cancellationToken)
        where TRequest : class
    {
        var validator = _serviceProvider.GetService<IValidator<TRequest>>();

        if (validator is not null)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            if (!result.IsValid)
                throw new ValidationException(result.Errors);
        }

        return await next(cancellationToken);
    }
}
