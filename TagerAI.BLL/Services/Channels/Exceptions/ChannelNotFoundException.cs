namespace TagerAI.BLL.Services.Channels.Exceptions;

public class ChannelNotFoundException : Exception
{
    public ChannelNotFoundException(Guid tenantId, string channelType, string externalAccountId)
        : base($"No channel found for tenant {tenantId}, type '{channelType}', account '{externalAccountId}'.")
    {
    }
}
