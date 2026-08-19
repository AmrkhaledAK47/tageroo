using System;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.DevTools;

public class DevContextBootstrapper : IDevContextBootstrapper
{
    private readonly IUnitOfWork _unitOfWork;

    public DevContextBootstrapper(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task EnsureContextExistsAsync(Guid tenantId, Guid conversationId, Guid customerId, CancellationToken ct = default)
    {
        var existingConv = await _unitOfWork.Conversations.GetByIdAsync(tenantId, conversationId, ct).ConfigureAwait(false);
        if (existingConv != null) return;

        var channelId = TagerAI.Common.Config.DevUiTestingConstants.ChannelId;
        var existingChannel = await _unitOfWork.Channels.GetByIdAsync(tenantId, channelId).ConfigureAwait(false);

        if (existingChannel == null)
        {
            await _unitOfWork.Channels.CreateAsync(new Channel
            {
                Id = channelId,
                TenantId = tenantId,
                Type = "instagram",
                ExternalAccountId = $"dev_instagram_{channelId}",
                DisplayName = "Dev Instagram",
                AccessToken = "dummy_token",
                Status = "connected",
                CreatedBy = Guid.Parse("7ba813ca-f2b2-48e5-b51e-c0d9349529c6"),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });
        }

        await _unitOfWork.Customers.CreateAsync(new Customer
        {
            Id = customerId,
            TenantId = tenantId,
            Name = "Dev Tester",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        });

        await _unitOfWork.CustomerChannels.CreateAsync(new CustomerChannel
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CustomerId = customerId,
            ChannelType = "instagram",
            ExternalChannelId = $"dev_customer_ig_{customerId}",
            Username = "dev_tester_ig",
            CreatedAt = DateTimeOffset.UtcNow
        });

        await _unitOfWork.Conversations.CreateAsync(new Conversation
        {
            Id = conversationId,
            TenantId = tenantId,
            CustomerId = customerId,
            ChannelId = channelId,
            ChannelType = "instagram",
            CustomerName = "Dev Tester",
            CustomerChannelHandle = $"dev_customer_ig_{customerId}",
            Status = "open",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        });

        await _unitOfWork.SaveChangesAsync(ct).ConfigureAwait(false);
    }
}
