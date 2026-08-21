using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public interface ICustomerChannelRepository
{
    /// <summary>
    /// Finds the customer channel identity matching the given external platform identifier.
    /// This is the lookup used by webhook FindOrCreate logic: when a DM arrives, the system
    /// checks here first to determine if the sender is an existing customer.
    /// </summary>
    Task<CustomerChannel?> GetByExternalChannelIdAsync(Guid tenantId, string channelType, string externalChannelId);

    /// <summary>
    /// Adds a new customer channel identity to the current unit of work.
    /// Called when a message arrives from a sender with no existing customer_channels match.
    /// </summary>
    Task<CustomerChannel> CreateAsync(CustomerChannel customerChannel);
}
