namespace TagerAI.BLL.Services.Channels.Exceptions;

public class InstagramTokenRefreshException : Exception
{
    public InstagramTokenRefreshException(string message) : base(message)
    {
    }

    public InstagramTokenRefreshException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
