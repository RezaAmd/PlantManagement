using Media.Contract;

namespace Media.Application.Abstractions;

public sealed record StoredUpload(MediaAssetEntity Asset, IReadOnlyList<MediaVariantEntity> Variants);

public interface IMediaStorageService
{
    Task<StoredUpload> StoreAsync(UploadMediaRequest request, CancellationToken cancellationToken);
    Stream Open(string key);
    void Delete(string key);
}
