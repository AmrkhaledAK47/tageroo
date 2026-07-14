using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface IChannelOAuthStateRepository
{
    Task CreateAsync(ChannelOAuthState state, CancellationToken cancellationToken = default);

    Task<ChannelOAuthState?> ConsumeAsync(string stateHash, string provider, DateTimeOffset now, CancellationToken cancellationToken = default);
}
