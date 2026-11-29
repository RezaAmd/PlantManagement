namespace Media.Application.Abstractions;

public interface ITemporaryMediaPolicy
{
    TimeSpan Lifetime { get; }
}
