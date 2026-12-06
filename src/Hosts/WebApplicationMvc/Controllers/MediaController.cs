using Media.Contract;
using Media.Contract.Enums;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Application.Exceptions;

namespace WebApplicationMvc.Controllers;

public class MediaController(
    IMediaService mediaService
    ) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Temp([FromForm] IFormFile file, CancellationToken cancellationToken)
    {
        var uploadResult = await mediaService.UploadTemporaryMediaAsync(new UploadTemporaryMediaRequest(
            Content: file.OpenReadStream(),
            FileName: file.FileName,
            ContentType: file.ContentType,
            Lifetime: TimeSpan.FromHours(5)),
            cancellationToken: cancellationToken);

        return Ok(uploadResult);
    }

    [HttpGet]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Thumbnail(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return NotFound();

        try
        {
            var file = await mediaService.GetMediaFileAsync(id, MediaVariantType.Thumbnail, cancellationToken);
            return File(file.Content, file.ContentType);
        }
        catch (Exception exception) when (exception is NotFoundRecordException or FileNotFoundException or DirectoryNotFoundException)
        {
            return NotFound();
        }
    }
}