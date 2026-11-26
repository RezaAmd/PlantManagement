#:project Media.Infrastructure/Media.Infrastructure.csproj
#:property PublishAot=false
#:sdk Microsoft.NET.Sdk.Web
using FluentValidation;
using Media.Contract;
using Media.Contract.Enums;
using Media.Infrastructure;

var directory = Directory.CreateTempSubdirectory("media-verification-");
var owner = new MediaOwner("Plant", Guid.NewGuid());
var builder = WebApplication.CreateBuilder();
builder.Configuration["Media:StorageRoot"] = directory.FullName;
builder.Configuration["Media:MaxUploadBytes"] = "1024";
builder.Configuration["ConnectionStrings:DefaultConnection"] = @"Server=(localdb)\MSSQLLocalDB;Database=PlantManagement;Trusted_Connection=True;TrustServerCertificate=True";
builder.Services.AddMediaModule(builder.Configuration);
await using var host = builder.Build();
await host.Services.MigrateMediaDatabaseAsync();
Guid imageId;
await using (var scope = host.Services.CreateAsyncScope())
{
    var media = scope.ServiceProvider.GetRequiredService<IMediaService>();
    using var pixel = new SkiaSharp.SKBitmap(1, 1);
    pixel.Erase(SkiaSharp.SKColors.Green);
    using var encoded = pixel.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
    byte[] png = encoded.ToArray();
    var image = await media.UploadMediaAsync(new(new MemoryStream(png), "leaf.png", "image/png", new(owner, MediaAttachmentRole.Cover)));
    imageId = image.Id;
    if (image.Variants.Count != 4 || image.Variants.Any(item => item.Width != 1 || item.Height != 1))
        throw new Exception("Unexpected image variants.");
}
await using (var scope = host.Services.CreateAsyncScope())
{
    var media = scope.ServiceProvider.GetRequiredService<IMediaService>();
    if ((await media.GetMediaByIdAsync(imageId)).Status != MediaStatus.Ready)
        throw new Exception("Asset not ready.");
    var attachment = (await media.GetOwnerMediaAsync(owner)).Single();
    await media.SetPrimaryAttachmentAsync(owner, attachment.Id);
    await media.ReorderAttachmentsAsync(owner, [attachment.Id]);
    await Reject(() => media.DeleteMediaAsync(imageId));
    var secondOwner = new MediaOwner("PropagationBatch", Guid.NewGuid());
    var shared = await media.AttachMediaAsync(imageId, new(secondOwner, MediaAttachmentRole.Gallery));
    await Reject(() => media.AttachMediaAsync(imageId, new(secondOwner, MediaAttachmentRole.Gallery)));
    await media.DetachMediaAsync(owner, attachment.Id);
    await Reject(() => media.DeleteMediaAsync(imageId));
    await media.DetachMediaAsync(secondOwner, shared.Id);
    var variant = await media.GetMediaFileAsync(imageId, MediaVariantType.Small);
    await using (var stream = variant.Content)
        if (stream.ReadByte() != 255 || stream.ReadByte() != 216)
            throw new Exception("Missing JPEG variant.");
    await media.DeleteMediaAsync(imageId);
    foreach (var (name, bytes) in new[] { ("audio.wav", "RIFF0000WAVEfmt "u8.ToArray()), ("sample.pdf", "%PDF-1.4\n%%EOF"u8.ToArray()), ("video.mp4", "\0\0\0\u0018ftypisom0000"u8.ToArray()) })
    {
        var asset = await media.UploadMediaAsync(new(new MemoryStream(bytes), name));
        var file = await media.GetMediaFileAsync(asset.Id, null);
        await using (var original = file.Content)
        {
            using var copy = new MemoryStream();
            await original.CopyToAsync(copy);
            if (!copy.ToArray().SequenceEqual(bytes) || asset.Variants.Count != 0)
                throw new Exception("Original did not round-trip.");
        }
        await media.DeleteMediaAsync(asset.Id);
    }
    await Reject(() => media.UploadMediaAsync(new(new MemoryStream([1]), "sample.exe")));
    await Reject(() => media.UploadMediaAsync(new(new MemoryStream([1]), "invalid.png")));
    await Reject(() => media.UploadMediaAsync(new(new MemoryStream(new byte[1025]), "big.pdf")));
}
directory.Delete();
Console.WriteLine("Media verification passed.");

static async Task Reject(Func<Task> operation)
{
    try { await operation(); }
    catch (ValidationException) { return; }
    throw new Exception("Expected validation failure.");
}
