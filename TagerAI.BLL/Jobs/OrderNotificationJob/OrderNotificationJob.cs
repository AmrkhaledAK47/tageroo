using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Email;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Repositories.Orders;

namespace TagerAI.BLL.Jobs.OrderNotificationJob
{
    public class OrderNotificationJob : IOrderNotificationJob
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOutboundMessageService _outboundMessageService;
        private readonly IEmailService _emailService;
        private readonly ILogger<OrderNotificationJob> _logger;
        private readonly EmailSettings _settings;

        public OrderNotificationJob(
            IOrderRepository orderRepository,
            IOutboundMessageService outboundMessageService,
            IEmailService emailService,
            ILogger<OrderNotificationJob> logger,
            IOptions<EmailSettings> settings)
        {
            _orderRepository = orderRepository;
            _outboundMessageService = outboundMessageService;
            _emailService = emailService;
            _logger = logger;
            _settings = settings.Value;
        }
        public async Task SendTrackingNotificationAsync(Guid tenantId, Guid orderId, Guid? convId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId, tenantId);

            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found for tracking notification", orderId);
                return;
            }

            var trackingLink = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/TrackOrder/{orderId}";

            if (convId.HasValue && convId.Value != Guid.Empty)
            {
                try
                {
                    await _outboundMessageService.SendAsync(
                        tenantId,
                        convId.Value,
                        $"Track your order here: {trackingLink}",
                        agentId: null,
                        clientMessageId: Guid.NewGuid(),
                        senderType: MessageSenderTypes.Agent);
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send tracking message via conversation {ConvId} for order {OrderId}, falling back to email", convId, orderId);
                    // fall through to email fallback instead of losing the notification entirely
                }
            }

            if (!string.IsNullOrWhiteSpace(order.Customer?.Email))
            {
                await _emailService.SendEmailForTrackingOrdernAsync(order.Customer.Email, order.Id);
                return;
            }

            _logger.LogWarning("No conversation or email found for order {OrderId}", order.Id);
        }
    }
}
