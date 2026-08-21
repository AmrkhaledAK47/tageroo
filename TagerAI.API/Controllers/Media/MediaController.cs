using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagerAI.BLL.Services.Media;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.API.Controllers.Media;

[ApiController]
[Authorize]
[Route("api/media")]
public class MediaController : ControllerBase
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly HashSet<string> AllowedMimeTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    private readonly IMediaStorageService _mediaStorageService;

    public MediaController(IMediaStorageService mediaStorageService)
    {
        _mediaStorageService = mediaStorageService;
    }

    /// <summary>
    /// Uploads a product image to Azure Blob Storage and returns its public URL.
    /// </summary>
    /// <remarks>
    /// Accepted MIME types: image/jpeg, image/png, image/webp. Maximum size: 5 MB.
    /// The caller must store the returned URL in the variant's <c>images</c> array.
    /// Uploaded blobs are never physically deleted (soft-delete policy).
    /// </remarks>
    [HttpPost("upload")]
    [ProducesResponseType(typeof(GeneralResult<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GeneralResult<string>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GeneralResult<string>>> Upload(IFormFile? file)
    {
        // --- Validation ---

        if (file is null || file.Length == 0)
        {
            return BadRequest(GeneralResult<string>.Fail(
                Errors.Validation(
                    "A non-empty file is required.",
                    ErrorCodes.Media.Upload.FileMissing)));
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return BadRequest(GeneralResult<string>.Fail(
                Errors.Validation(
                    $"File size exceeds the maximum allowed limit of {MaxFileSizeBytes / 1024 / 1024} MB.",
                    ErrorCodes.Media.Upload.FileTooLarge)));
        }

        if (!AllowedMimeTypes.Contains(file.ContentType))
        {
            return BadRequest(GeneralResult<string>.Fail(
                Errors.Validation(
                    $"Unsupported MIME type '{file.ContentType}'. Allowed types: image/jpeg, image/png, image/webp.",
                    ErrorCodes.Media.Upload.UnsupportedMimeType)));
        }

        // --- Upload ---

        // Stream is opened here (API layer) and passed as a pure Stream to the BLL,
        // satisfying the architectural rule: BLL never references IFormFile.
        await using var stream = file.OpenReadStream();

        var result = await _mediaStorageService.UploadAsync(stream, file.FileName, file.ContentType);

        if (!result.Success)
        {
            return StatusCode(StatusCodes.Status502BadGateway, result);
        }

        return Ok(result);
    }
}
