using Microsoft.Extensions.Caching.Distributed;

namespace SharedKernel.Application.Abstractions;

public interface ICacheProvider
{
    Task SetAsync<TCacheModel>(string key, TCacheModel model,
        DistributedCacheEntryOptions options, CancellationToken cancellationToken = default)
        where TCacheModel : ICacheModel;

    Task<TCacheModel?> GetAsync<TCacheModel>(string key,
        CancellationToken cancellationToken = default);
}