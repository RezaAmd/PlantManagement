# Media
Reference only Media.Contract and inject IMediaService. Both host composition roots register Media and apply its SQL Server migrations. No public download route or static mount is provided: the calling module must authorize the owner and verify its existence before accepting uploads, changing attachments or returning bytes.

```csharp
using Media.Contract;
using Media.Contract.Enums;

var owner = new MediaOwner("Plant", plantId);
var asset = await media.UploadMediaAsync(new UploadMediaRequest(input, "leaf.jpg", "image/jpeg",
    new AttachmentRequest(owner, MediaAttachmentRole.Gallery, "Leaf detail")), token);
var detail = await media.GetMediaByIdAsync(asset.Id, token);
var attachments = await media.GetOwnerMediaAsync(owner, token);
var file = await media.GetMediaFileAsync(asset.Id, MediaVariantType.Thumbnail, token);
await using var content = file.Content;
await content.CopyToAsync(destination, token);
```

Pass a null variant for the original. The caller owns the upload stream and must dispose the returned download stream. Serve originals as attachments with a safe Content-Disposition and X-Content-Type-Options: nosniff. File signatures are format checks, not malware detection or document sanitization.

Upload bounds the actual bytes read, checks extension, supplied MIME and signature, hashes the original and decodes images with a pixel limit. JPEG variants fit within a square without upscaling. Only fully stored uploads become Ready. WAV, MP4 and PDF are not decoded or transcoded. There are no background jobs. Image metadata and animation are not reproduced in derivatives.

Use AttachMediaAsync to share an asset, DetachMediaAsync to remove only the specified owner's relationship. Owner types are stable ASCII alphanumeric tokens up to 64 characters. One attachment per owner/asset/role and at most one primary per owner are enforced in SQL. ReorderAttachmentsAsync takes the owner's complete ordered ID list. DeleteMediaAsync refuses referenced assets; unreferenced assets are hidden before unlinking files. Retry deletion on storage failure.

## Configuration
Run the integration checks from the repository root with `dotnet run --file src/Modules/Media/VerifyMedia.cs`. This uses the development LocalDB database, random owner IDs and a temporary directory.

Set these under the Media section (environment example: Media__StorageRoot). Defaults:

| Setting | Default |
| --- | --- |
| StorageRoot | ../PlantManagementMedia relative to the host content root |
| MaxUploadBytes | 26214400 |
| MaxImagePixels | 16000000 |
| AllowedExtensions:Image / Audio / Video / Document | .jpg,.jpeg,.png / .wav / .mp4 / .pdf |
| AllowedMimeTypes | image/jpeg,image/png,audio/wav,video/mp4,application/pdf |
| Dimensions:Thumbnail / Small / Medium / Large | 160 / 480 / 960 / 1600 pixels |
| Quality | 82 (JPEG) |
| RetainOriginals | true; false is rejected because original retrieval is guaranteed |

Allow lists are comma-separated and may narrow but not expand the built-in signature checks. MP4 accepts common isom, iso2 and mp4 brands. No SVG, Office documents or arbitrary containers. Configure both hosts with the same persistent absolute directory on deployment, outside httpdocs and wwwroot. Grant only the application identity read/write/delete permissions; do not allow untrusted users to create links there. Back up the directory together with the media schema. Set hosting request limits and per-user authorization/quotas separately.

SQL and disk do not share a transaction: a process crash or uncertain SQL outcome during upload can leave unreferenced files. Reconcile offline against asset and variant storage keys before removing old orphans. Do not clean the directory during uploads.
