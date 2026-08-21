using System.Net;

namespace TagerAI.BLL.Services.Channels.Exceptions;

public sealed class ChannelProviderException : Exception
{
    public ChannelProviderException(
        string message,
        HttpStatusCode? statusCode,
        bool isTransient,
        bool isAuthenticationFailure = false,
        TimeSpan? retryAfter = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        IsTransient = isTransient;
        IsAuthenticationFailure = isAuthenticationFailure;
        RetryAfter = retryAfter;
    }

    public HttpStatusCode? StatusCode { get; }

    public bool IsTransient { get; }

    public bool IsAuthenticationFailure { get; }

    public TimeSpan? RetryAfter { get; }
}
