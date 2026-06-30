using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class CustomerChannelRepository : ICustomerChannelRepository
{
    private readonly AppDbContext _context;

    public CustomerChannelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerChannel?> GetByExternalChannelIdAsync(Guid tenantId, string channelType, string externalChannelId)
    {
        return await _context.CustomerChannels
            .FirstOrDefaultAsync(customerChannel =>
                customerChannel.TenantId == tenantId &&
                customerChannel.ChannelType == channelType &&
                customerChannel.ExternalChannelId == externalChannelId);
    }

    public async Task<CustomerChannel> CreateAsync(CustomerChannel customerChannel)
    {
        await _context.CustomerChannels.AddAsync(customerChannel);

        return customerChannel;
    }
}
