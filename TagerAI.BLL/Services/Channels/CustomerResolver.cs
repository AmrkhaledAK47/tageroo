using Microsoft.Extensions.Logging;
using TagerAI.BLL.DTOs.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Services.Channels;

public class CustomerResolver : ICustomerResolver
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CustomerResolver> _logger;

    public CustomerResolver(IUnitOfWork unitOfWork, ILogger<CustomerResolver> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Customer> ResolveAsync(Guid tenantId, IncomingMessageDto dto)
    {
        var customerChannel = await _unitOfWork.CustomerChannels
            .GetByExternalChannelIdAsync(tenantId, dto.ChannelType, dto.SenderExternalId);

        if (customerChannel is not null)
        {
            var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(tenantId, customerChannel.CustomerId);

            if (existingCustomer is null)
            {
                throw new InvalidOperationException(
                    $"CustomerChannel {customerChannel.Id} references missing customer {customerChannel.CustomerId}.");
            }

            await _unitOfWork.Customers.UpdateLastActiveAsync(tenantId, existingCustomer.Id, dto.Timestamp);

            return existingCustomer;
        }

        var now = DateTimeOffset.UtcNow;
        var newCustomer = new Customer
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = FirstNonEmpty(dto.SenderDisplayName, dto.SenderUsername),
            LastActiveAt = dto.Timestamp,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Customers.CreateAsync(newCustomer);

        var newCustomerChannel = new CustomerChannel
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CustomerId = newCustomer.Id,
            ChannelType = dto.ChannelType,
            ExternalChannelId = dto.SenderExternalId,
            Username = dto.SenderUsername,
            ProfilePictureUrl = dto.SenderProfilePictureUrl,
            CreatedAt = now
        };

        await _unitOfWork.CustomerChannels.CreateAsync(newCustomerChannel);
        newCustomer.Channels.Add(newCustomerChannel);

        _logger.LogInformation(
            "New customer created for tenant {TenantId}, externalId {SenderExternalId}",
            tenantId,
            dto.SenderExternalId);

        return newCustomer;
    }

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
}
