using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Media;

/// <summary>
/// Abstracts binary-media persistence. The BLL speaks pure streams — no HTTP types cross this boundary.
/// </summary>
public interface IMediaStorageService
{
    /// <summary>
    /// Uploads a media stream to the backing store and returns its public URL.
    /// </summary>
    /// <param name="stream">The raw byte stream to upload. Must be readable and positioned at offset 0.</param>
    /// <param name="fileName">The original client-side file name (used only for extension inference if needed).</param>
    /// <param name="contentType">The MIME type to store in blob metadata (e.g. <c>image/jpeg</c>).</param>
    /// <returns>
    /// A <see cref="GeneralResult{T}"/> wrapping the public HTTPS URL of the uploaded blob on success,
    /// or a <c>Failure</c> error on any Azure-side exception.
    /// </returns>
    Task<GeneralResult<string>> UploadAsync(Stream stream, string fileName, string contentType);
}
