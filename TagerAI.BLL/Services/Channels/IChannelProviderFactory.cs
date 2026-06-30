using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.BLL.Services.Channels;

public interface IChannelProviderFactory
{
    /// <summary>
    /// Resolves the IChannelProvider implementation for the given channel type.
    /// Throws NotSupportedException if no provider is registered for that type.
    /// </summary>
    IChannelProvider GetProvider(string channelType);
}
