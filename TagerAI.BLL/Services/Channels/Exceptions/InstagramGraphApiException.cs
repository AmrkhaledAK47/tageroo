using System.Net;

namespace TagerAI.BLL.Services.Channels.Exceptions;

public sealed class InstagramGraphApiException : Exception
{
    public InstagramGraphApiException(string operation, HttpStatusCode statusCode, string responseBody)
        : base($"Instagram Graph API operation '{operation}' failed with status {(int)statusCode}: {responseBody}")
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
