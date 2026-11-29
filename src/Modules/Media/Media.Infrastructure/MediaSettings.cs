using Media.Contract.Enums;
using Microsoft.Extensions.Configuration;

namespace Media.Infrastructure;

internal sealed class MediaSettings
{
    public string StorageRoot { get; set; } = "../PlantManagementMedia";
    public long MaxUploadBytes { get; set; } = 25 * 1024 * 1024;
    public int MaxImagePixels { get; set; } = 16_000_000;
    public int Quality { get; set; } = 82;
    public bool RetainOriginals { get; set; } = true;
    public double TemporaryUploadLifetimeMinutes { get; set; } = 24 * 60;
    public Dictionary<MediaVariantType, int> Dimensions { get; set; } = new()
    {
        [MediaVariantType.Thumbnail] = 160, [MediaVariantType.Small] = 480,
        [MediaVariantType.Medium] = 960, [MediaVariantType.Large] = 1600
    };
    public Dictionary<string, string> AllowedExtensions { get; set; } = new()
    {
        ["Image"] = ".jpg,.jpeg,.png,.webp", ["Audio"] = ".wav", ["Video"] = ".mp4", ["Document"] = ".pdf"
    };
    public string AllowedMimeTypes { get; set; } = "image/jpeg,image/png,image/webp,audio/wav,video/mp4,application/pdf";

    public static MediaSettings From(IConfiguration section)
    {
        MediaSettings settings = new();
        section.Bind(settings);
        if (string.IsNullOrWhiteSpace(settings.StorageRoot) || settings.MaxUploadBytes <= 0 || settings.MaxImagePixels <= 0 ||
            settings.Quality is < 1 or > 100 || !settings.RetainOriginals ||
            settings.TemporaryUploadLifetimeMinutes is <= 0 or > 24 * 60 ||
            settings.Dimensions.Any(pair => !Enum.IsDefined(pair.Key) || pair.Value is < 1 or > 8192))
            throw new InvalidOperationException("Invalid Media configuration. Original retention is required.");
        return settings;
    }
}
