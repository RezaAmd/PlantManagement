using System.Security.Cryptography;
using FluentValidation;
using Media.Application.Abstractions;
using Media.Contract;
using Media.Domain.Entities;
using Microsoft.Extensions.Hosting;
using SkiaSharp;

namespace Media.Infrastructure;

internal sealed class LocalMediaStorage(MediaSettings settings, IHostEnvironment environment) : IMediaStorageService
{
    private readonly string root = Path.GetFullPath(settings.StorageRoot, environment.ContentRootPath);

    private string Resolve(string key)
    {
        if (!Guid.TryParseExact(key, "N", out _))
            throw new InvalidDataException("Invalid media key.");
        return Path.Combine(root, key);
    }

    public Stream Open(string key) => new FileStream(Resolve(key), FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
    public void Delete(string key) => File.Delete(Resolve(key));

    private FileStream Allocate(List<string> keys, out string key)
    {
        key = Guid.NewGuid().ToString("N");
        var file = new FileStream(Resolve(key), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 65536, true);
        keys.Add(key);
        return file;
    }

    public async Task<StoredUpload> StoreAsync(UploadMediaRequest request, CancellationToken cancellationToken)
    {
        var name = request.FileName;
        if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name.IndexOfAny(['/', '\\', ':']) >= 0 ||
            name.Any(char.IsControl) || request.Content?.CanRead != true)
            throw new ValidationException("Invalid file name or stream.");
        var ext = Path.GetExtension(name).ToLowerInvariant();
        (string category, string mime) = ext switch
        {
            ".jpg" or ".jpeg" => ("Image", "image/jpeg"), ".png" => ("Image", "image/png"),
            ".webp" => ("Image", "image/webp"),
            ".wav" => ("Audio", "audio/wav"), ".mp4" => ("Video", "video/mp4"),
            ".pdf" => ("Document", "application/pdf"), _ => throw new ValidationException("Unsupported file type.")
        };
        if (!settings.AllowedExtensions.TryGetValue(category, out var allowed) || !Contains(allowed, ext) ||
            !Contains(settings.AllowedMimeTypes, mime) || request.ContentType is not (null or "application/octet-stream")
            && !string.Equals(request.ContentType, mime, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("File type not allowed.");
        Directory.CreateDirectory(root);
        List<string> keys = [];
        try
        {
            await using var file = Allocate(keys, out var key);
            byte[] buffer = new byte[65536];
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            int count;
            while ((count = await request.Content.ReadAsync(buffer, cancellationToken)) != 0)
            {
                if (count > settings.MaxUploadBytes - file.Position)
                    throw new ValidationException("File exceeds the upload limit.");
                hash.AppendData(buffer, 0, count);
                await file.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
            }
            file.Position = 0;
            byte[] header = new byte[Math.Min(32, file.Length)];
            await file.ReadExactlyAsync(header, cancellationToken);
            if (!Matches(ext, header))
                throw new ValidationException("File signature does not match its type.");
            var asset = MediaAssetEntity.Create(name, key, mime, ext, file.Length, checksum: Convert.ToHexString(hash.GetHashAndReset()));
            List<MediaVariantEntity> variants = [];
            if (category == "Image")
            {
                file.Position = 0;
                using var input = new SKManagedStream(file, false);
                using var codec = SKCodec.Create(input) ?? throw new ValidationException("Invalid image.");
                var info = codec.Info;
                if (info.Width <= 0 || info.Height <= 0 || (long)info.Width * info.Height > settings.MaxImagePixels)
                    throw new ValidationException("Image exceeds the pixel limit.");
                using var image = new SKBitmap(info.Width, info.Height);
                if (codec.GetPixels(image.Info, image.GetPixels()) != SKCodecResult.Success)
                    throw new ValidationException("Invalid image content.");
                asset.Width = image.Width;
                asset.Height = image.Height;
                foreach (var (type, edge) in settings.Dimensions)
                {
                    var scale = Math.Min(1d, (double)edge / Math.Max(image.Width, image.Height));
                    cancellationToken.ThrowIfCancellationRequested();
                    using var resized = image.Resize(new SKImageInfo(Math.Max(1, (int)Math.Round(image.Width * scale)),
                        Math.Max(1, (int)Math.Round(image.Height * scale))), new SKSamplingOptions(SKFilterMode.Linear))
                        ?? throw new InvalidOperationException("Image resize failed.");
                    await using var output = Allocate(keys, out var variantKey);
                    using var encoded = resized.Encode(SKEncodedImageFormat.Jpeg, settings.Quality)
                        ?? throw new InvalidOperationException("Image encoding failed.");
                    encoded.SaveTo(output);
                    variants.Add(MediaVariantEntity.Create(asset.Id, type, variantKey, "image/jpeg", resized.Width, resized.Height, output.Length));
                }
            }
            return new(asset, variants);
        }
        catch
        {
            foreach (var key in keys)
                Delete(key);
            throw;
        }
    }

    private static bool Contains(string list, string value) =>
        list.Split(',', StringSplitOptions.TrimEntries).Contains(value, StringComparer.OrdinalIgnoreCase);

    private static bool Matches(string ext, ReadOnlySpan<byte> bytes) => ext switch
    {
        ".jpg" or ".jpeg" => bytes.StartsWith((ReadOnlySpan<byte>)[255, 216, 255]),
        ".png" => bytes.StartsWith((ReadOnlySpan<byte>)[137, 80, 78, 71, 13, 10, 26, 10]),
        ".webp" => bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8),
        ".wav" => bytes.Length >= 16 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WAVE"u8),
        ".mp4" => bytes.Length >= 16 && bytes[4..].StartsWith("ftyp"u8) &&
            (bytes[8..].StartsWith("isom"u8) || bytes[8..].StartsWith("mp4"u8) || bytes[8..].StartsWith("iso2"u8)),
        ".pdf" => bytes.StartsWith("%PDF-"u8),
        _ => false
    };
}
