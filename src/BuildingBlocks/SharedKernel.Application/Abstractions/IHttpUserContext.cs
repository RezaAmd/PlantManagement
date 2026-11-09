namespace SharedKernel.Application.Abstractions;

public interface IHttpUserContext
{
    bool IsAuthenticated { get; }
    Guid UserId { get; }
}
