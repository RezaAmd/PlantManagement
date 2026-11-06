using SharedKernel.Domain.Primitives;

namespace SharedKernel.Domain.Abstractions;

public interface INotificationHandler<TNotification> where TNotification : INotification
{
    Task Handle(TNotification notification, CancellationToken cancellationToken);
}
