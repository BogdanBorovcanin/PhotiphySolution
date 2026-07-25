using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Photiphy.Application.Common.Messaging;
using Photiphy.Application.Features.PhotoManagement.DownloadPhoto;
using Photiphy.Application.Features.PhotoManagement.ListPhotos;
using Photiphy.Application.Features.PhotoManagement.UploadPhoto;

namespace Photiphy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PhotosController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhotoDto>>> List(CancellationToken cancellationToken)
    {
        var photos = await sender.Send(new ListPhotosQuery(), cancellationToken);
        return Ok(photos);
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<ActionResult<Guid>> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "A file is required.",
            });
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadPhotoCommand(
            stream, file.FileName, file.ContentType, file.Length);

        var id = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Download), new { id }, id);
    }

    [HttpGet("{id:guid}/content")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var photo = await sender.Send(new DownloadPhotoQuery(id), cancellationToken);

        // FileStreamResult disposes the stream once the response is written.
        return File(photo.Content.Stream, photo.Content.ContentType, photo.FileName);
    }
}
