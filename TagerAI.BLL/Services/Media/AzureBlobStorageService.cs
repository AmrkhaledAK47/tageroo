using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;

namespace TagerAI.BLL.Services.Media;

/// <summary>
/// Azure Blob Storage implementation of <see cref="IMediaStorageService"/>.
///
/// Upload-only by design: no DeleteAsync is provided. The system uses soft-deletes, and historical
/// order line-item snapshots reference blob URLs that must remain accessible indefinitely.
/// </summary>
public sealed class AzureBlobStorageService : IMediaStorageService
{
    private const string ConnectionStringKey = "AzureBlobStorage";
    private const string ContainerNameKey    = "AzureStorage:ProductImageContainer";

    private readonly string _connectionString;
    private readonly string _containerName;

    public AzureBlobStorageService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(ConnectionStringKey)
            ?? throw new InvalidOperationException(
                $"Missing required connection string '{ConnectionStringKey}'.");

        _containerName = configuration[ContainerNameKey]
            ?? throw new InvalidOperationException(
                $"Missing required configuration key '{ContainerNameKey}'.");
    }

    /// <inheritdoc/>
    public async Task<GeneralResult<string>> UploadAsync(Stream stream, string fileName, string contentType)
    {
        try
        {
            var serviceClient   = new BlobServiceClient(_connectionString);
            var containerClient = serviceClient.GetBlobContainerClient(_containerName);

            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var extension  = Path.GetExtension(fileName).TrimStart('.');
            var blobName   = extension.Length > 0
                ? $"{Guid.NewGuid()}.{extension}"
                : Guid.NewGuid().ToString();

            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            });

            return GeneralResult<string>.Ok(blobClient.Uri.ToString());
        }
        catch (RequestFailedException ex)
        {
            return GeneralResult<string>.Fail(
                Errors.Failure(
                    $"Azure Blob Storage upload failed: {ex.Message}",
                    ErrorCodes.Media.Upload.AzureRequestFailed));
        }
        catch (Exception ex)
        {
            return GeneralResult<string>.Fail(
                Errors.Failure(
                    $"Unexpected error during media upload: {ex.Message}",
                    ErrorCodes.Media.Upload.Unexpected));
        }
    }
}
