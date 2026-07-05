using System.Text;
using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.API.Validators;

public interface IHmacValidator
{
    /// <summary>
    /// Reads the raw request body and validates the Instagram HMAC-SHA256
    /// signature from the X-Hub-Signature-256 header.
    /// Returns (isValid: true, rawBody: string) on success.
    /// Returns (isValid: false, rawBody: string) if signature is invalid.
    /// Returns (isValid: false, rawBody: empty) if body cannot be read.
    /// </summary>
    Task<(bool IsValid, string RawBody)> ValidateAsync(HttpRequest request, string channelType);
}

public class HmacValidator : IHmacValidator
{
    private const string InstagramSignatureHeader = "X-Hub-Signature-256";

    private readonly IChannelProviderFactory _factory;
    private readonly ILogger<HmacValidator> _logger;

    public HmacValidator(IChannelProviderFactory factory, ILogger<HmacValidator> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<(bool IsValid, string RawBody)> ValidateAsync(HttpRequest request, string channelType)
    {
        string rawBody;

        try
        {
            request.EnableBuffering();

            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            rawBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or NotSupportedException)
        {
            _logger.LogWarning(exception, "Unable to read request body for webhook signature validation.");
            return (false, string.Empty);
        }

        if (!request.Headers.TryGetValue(InstagramSignatureHeader, out var signatureHeader))
        {
            return (false, rawBody);
        }

        var provider = _factory.GetProvider(channelType);
        var isValid = provider.ValidateSignature(rawBody, signatureHeader.ToString());

        return (isValid, rawBody);
    }
}
