using TagerAI.BLL.DTOs.Channels;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface ICustomerResolver
{
    /// <summary>
    /// Resolves the customer for an incoming message.
    /// Looks up customer_channels by (tenantId, channelType, senderExternalId).
    /// If found: updates LastActiveAt and returns the existing customer.
    /// If not found: creates a new Customer and CustomerChannel row (both queued,
    /// not committed - caller owns the SaveChangesAsync).
    /// </summary>
    Task<Customer> ResolveAsync(Guid tenantId, IncomingMessageDto dto);
}
