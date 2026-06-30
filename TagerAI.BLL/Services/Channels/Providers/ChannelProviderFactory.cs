using TagerAI.BLL.Services.Channels.Interfaces;

namespace TagerAI.BLL.Services.Channels.Providers;

public class ChannelProviderFactory : IChannelProviderFactory
{
    private readonly Dictionary<string, IChannelProvider> _providers;

    public ChannelProviderFactory(IEnumerable<IChannelProvider> providers)
    {
        _providers = providers.ToDictionary(
            provider => provider.ChannelType,
            provider => provider,
            StringComparer.OrdinalIgnoreCase);
    }

    public IChannelProvider GetProvider(string channelType)
    {
        if (_providers.TryGetValue(channelType, out var provider))
        {
            return provider;
        }

        throw new NotSupportedException($"No channel provider registered for type '{channelType}'");
    }
}
