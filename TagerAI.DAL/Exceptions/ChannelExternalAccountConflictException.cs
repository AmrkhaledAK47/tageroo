namespace TagerAI.DAL.Exceptions;

public sealed class ChannelExternalAccountConflictException : Exception
{
    public ChannelExternalAccountConflictException(Exception innerException)
        : base("The external channel account is already connected.", innerException)
    {
    }
}
