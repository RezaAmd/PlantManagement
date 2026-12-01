using Media.Contract;
using Microsoft.AspNetCore.Mvc;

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
            FileName: Guid.NewGuid().ToString(),
            ContentType: file.ContentType,
            Lifetime: TimeSpan.FromHours(5)),
            cancellationToken: cancellationToken);

        return View(uploadResult);
    }
}
