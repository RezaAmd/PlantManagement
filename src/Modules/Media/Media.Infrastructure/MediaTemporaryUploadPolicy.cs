using Media.Application.Abstractions;

namespace Media.Infrastructure;

internal sealed class MediaTemporaryUploadPolicy(MediaSettings settings) : ITemporaryMediaPolicy
{
    public TimeSpan Lifetime { get; } = TimeSpan.FromMinutes(settings.TemporaryUploadLifetimeMinutes);
}
