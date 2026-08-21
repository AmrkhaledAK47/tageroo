using System.Text.Json;
using Microsoft.Extensions.Logging;
using Hangfire;
using MailKit.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using TagerAI.BLL.DTOs.Orders;
using TagerAI.BLL.Infrastructure.Email;
using TagerAI.BLL.Jobs;
using TagerAI.BLL.Jobs.OrderNotificationJob;
using TagerAI.BLL.Services.Channels;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Notifications;
using TagerAI.Common.GeneralResult;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Catalog.Enums;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.Data.Models.Orders.Enums;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.DAL.UnitOfWork;
using static Org.BouncyCastle.Math.EC.ECCurve;



namespace TagerAI.BLL.Services.Orders;

public class OrderDraftService : IOrderDraftService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly EmailSettings _settings;
    private readonly IOutboundMessageService _OutboundMessageService;
    private readonly ICurrentTenantAccessor _CurrentTenantAccessor;
    private readonly IOrderRepository _OrderRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderDraftService> _logger;
    private readonly IEmailService _emailService;

    public OrderDraftService(IUnitOfWork unitOfWork, IBackgroundJobClient backgroundJobClient, IOrderRepository OrderRepository ,IOptions<EmailSettings> options, IOutboundMessageService IOutboundMessageService ,ICurrentTenantAccessor CurrentTenantAccessor, INotificationService notificationService,IEmailService emailService 
        , ILogger<OrderDraftService> logger)
    {
        _unitOfWork = unitOfWork;
        _backgroundJobClient = backgroundJobClient;
        _settings = options.Value;
        _OutboundMessageService = IOutboundMessageService;
        _OrderRepository = OrderRepository;
        _CurrentTenantAccessor = CurrentTenantAccessor;
        _backgroundJobClient = backgroundJobClient;
        _notificationService = notificationService;
        _logger = logger;
        _emailService = emailService;
    }

    public async Task<GeneralResult<OrderDraftResponseDto>> GetDraftAsync(Guid tenantId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.OrderDrafts.GetConversationWithCustomerAsync(conversationId, tenantId, cancellationToken);

        if (conversation == null)
            return GeneralResult<OrderDraftResponseDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

        var draft = await _unitOfWork.OrderDrafts.GetByConversationIdAsync(conversationId, tenantId, cancellationToken);

        var response = new OrderDraftResponseDto
        {
            ConversationId = conversationId,
            CustomerId = conversation.CustomerId,
            CustomerName = conversation.CustomerName ?? conversation.Customer?.Name,
            CustomerAvatar = conversation.CustomerName?.FirstOrDefault().ToString(),
            CustomerPhone = conversation.Customer?.Phone,
            CustomerCity = conversation.Customer?.City,
            IsValid = true,
            CartTotal = 0,
            Lines = new List<OrderDraftItemResponseDto>()
        };

        if (draft == null || string.IsNullOrWhiteSpace(draft.Items) || draft.Items == "[]")
        {
            return GeneralResult<OrderDraftResponseDto>.Ok(response);
        }

        var savedItems = JsonSerializer.Deserialize<List<SaveOrderDraftItemDto>>(draft.Items, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new List<SaveOrderDraftItemDto>();

        var productIds = savedItems.Select(i => i.ProductId).Distinct().ToList();
        var variantIds = savedItems.Select(i => i.ProductVariantId).Distinct().ToList();
        var sizeIds = savedItems.Select(i => i.SizeStockId).Distinct().ToList();

        var products = await _unitOfWork.Products.GetByIdsAsync(productIds, cancellationToken);
        var variants = await _unitOfWork.ProductVariants.GetByIdsAsync(variantIds, cancellationToken);
        var sizes = await _unitOfWork.ProductVariantSizeStocks.GetByIdsAsync(sizeIds, cancellationToken);

        foreach (var item in savedItems)
        {
            var line = new OrderDraftItemResponseDto
            {
                ProductId = item.ProductId,
                ProductVariantId = item.ProductVariantId,
                SizeStockId = item.SizeStockId,
                Quantity = item.Quantity,
                IsValid = true
            };

            products.TryGetValue(item.ProductId, out var product);
            variants.TryGetValue(item.ProductVariantId, out var variant);
            sizes.TryGetValue(item.SizeStockId, out var size);

            if (product == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Product no longer exists.");
            }
            else
            {
                line.ProductName = product.Name;
                if (product.DeletedAt != null || product.Status != ProductStatuses.Active)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add("Product is inactive or deleted.");
                }
            }

            if (variant == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Variant no longer exists.");
            }
            else
            {
                line.VariantName = variant.Color ?? variant.Sku ?? "Default";
                line.UnitPrice = variant.Price;
                if (variant.DeletedAt != null || variant.Status != ProductStatuses.Active)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add("Variant is inactive or deleted.");
                }
            }

            if (size == null)
            {
                line.IsValid = false;
                line.ValidationReasons.Add("Size no longer exists.");
            }
            else
            {
                line.SizeName = size.SizeLabel;
                if (size.StockQuantity < item.Quantity)
                {
                    line.IsValid = false;
                    line.ValidationReasons.Add($"Insufficient stock (Only {size.StockQuantity} available).");
                }
            }

            line.LineTotal = line.UnitPrice * line.Quantity;
            response.CartTotal += line.LineTotal;
            if (!line.IsValid) response.IsValid = false;

            response.Lines.Add(line);
        }

        return GeneralResult<OrderDraftResponseDto>.Ok(response);
    }

    public async Task<GeneralResult<OrderDraftResponseDto>> SaveDraftAsync(Guid tenantId, Guid conversationId, Guid userId, SaveOrderDraftRequest request, CancellationToken cancellationToken = default)
    {
        var conversation = await _unitOfWork.OrderDrafts.GetConversationAsync(conversationId, tenantId, cancellationToken);

        if (conversation == null)
            return GeneralResult<OrderDraftResponseDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

        var draft = await _unitOfWork.OrderDrafts.GetByConversationIdAsync(conversationId, tenantId, cancellationToken);

        string itemsJson = JsonSerializer.Serialize(request.Items ?? Array.Empty<SaveOrderDraftItemDto>(), new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (draft == null)
        {
            draft = new OrderDraft
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                ConversationId = conversationId,
                CustomerId = conversation.CustomerId,
                Items = itemsJson,
                Source = "manual",
                AiMeta = null,
                CreatedBy = userId,
                UpdatedBy = userId,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await _unitOfWork.OrderDrafts.AddAsync(draft, cancellationToken);
        }
        else
        {
            draft.Items = itemsJson;
            draft.Source = "manual";
            draft.AiMeta = null;
            draft.UpdatedBy = userId;
            draft.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _unitOfWork.OrderDrafts.SaveChangesAsync(cancellationToken);

        return await GetDraftAsync(tenantId, conversationId, cancellationToken);
    }

    public async Task<GeneralResult<bool>> ClearDraftAsync(Guid tenantId, Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var draft = await _unitOfWork.OrderDrafts.GetByConversationIdAsync(conversationId, tenantId, cancellationToken);

        if (draft != null)
        {
            draft.Items = "[]";
            draft.AiMeta = null;
            draft.Source = "manual";
            draft.UpdatedBy = userId;
            draft.UpdatedAt = DateTimeOffset.UtcNow;
            await _unitOfWork.OrderDrafts.SaveChangesAsync(cancellationToken);
        }

        return GeneralResult<bool>.Ok(true);
    }

    public async Task<GeneralResult<OrderSummaryDto>> ConfirmDraftAsync(Guid tenantId, Guid conversationId, Guid userId, bool confirmedByAi = false, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _unitOfWork.OrderDrafts.BeginTransactionAsync(cancellationToken);

        try
        {
            var conversation = await _unitOfWork.OrderDrafts.GetConversationWithCustomerAsync(conversationId, tenantId, cancellationToken);

            if (conversation == null)
                return GeneralResult<OrderSummaryDto>.Fail(new Error("NotFound", "ConversationNotFound", "Conversation not found."));

            var draft = await _unitOfWork.OrderDrafts.GetForUpdateAsync(conversationId, tenantId, cancellationToken);

            if (draft == null || string.IsNullOrWhiteSpace(draft.Items) || draft.Items == "[]")
                return GeneralResult<OrderSummaryDto>.Fail(new Error("Validation", "CartEmpty", "The order cart is empty."));

            var savedItems = JsonSerializer.Deserialize<List<SaveOrderDraftItemDto>>(draft.Items, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new List<SaveOrderDraftItemDto>();

            if (!savedItems.Any())
                return GeneralResult<OrderSummaryDto>.Fail(new Error("Validation", "CartEmpty", "The order cart is empty."));

            var productIds = savedItems.Select(i => i.ProductId).Distinct().ToList();
            var variantIds = savedItems.Select(i => i.ProductVariantId).Distinct().ToList();
            var sizeIds = savedItems.Select(i => i.SizeStockId).Distinct().ToList();

            var products = await _unitOfWork.Products.GetByIdsAsync(productIds, cancellationToken);
            var variants = await _unitOfWork.ProductVariants.GetByIdsAsync(variantIds, cancellationToken);
            var sizes = await _unitOfWork.ProductVariantSizeStocks.GetByIdsForUpdateAsync(sizeIds, cancellationToken);

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;
            var errors = new List<Error>();

            var ownerQuery = _unitOfWork.TenantMemberships.GetQueryable()
                .Where(m => m.TenantId == tenantId && m.Role == "owner" && m.Status == "active")
                .Select(m => m.UserId)
                .Take(1);
            Guid? ownerId = ownerQuery.FirstOrDefault();

            var lowStockEvents = new List<(Guid variantId, string productName, string sizeLabel, int stockQuantity)>();

            foreach (var item in savedItems)
            {
                products.TryGetValue(item.ProductId, out var product);
                variants.TryGetValue(item.ProductVariantId, out var variant);
                sizes.TryGetValue(item.SizeStockId, out var size);

                if (product == null || product.DeletedAt != null || product.Status != ProductStatuses.Active)
                {
                    errors.Add(new Error("Validation", "InvalidProduct", $"Product {item.ProductId} is invalid or inactive."));
                    continue;
                }

                if (variant == null || variant.DeletedAt != null || variant.Status != ProductStatuses.Active)
                {
                    errors.Add(new Error("Validation", "InvalidVariant", $"Variant {item.ProductVariantId} is invalid or inactive."));
                    continue;
                }

                if (size == null)
                {
                    errors.Add(new Error("Validation", "InvalidSize", $"Size {item.SizeStockId} no longer exists."));
                    continue;
                }

                if (size.StockQuantity < item.Quantity)
                {
                    errors.Add(new Error("Validation", "InsufficientStock", $"Insufficient stock for {product.Name} - {size.SizeLabel}."));
                    continue;
                }

                // Decrease stock safely
                size.StockQuantity -= item.Quantity;

                if (ownerId.HasValue && size.StockQuantity <= variant.LowStockThreshold)
                {
                    lowStockEvents.Add((variant.Id, product.Name, size.SizeLabel, size.StockQuantity));
                }

                var lineTotal = variant.Price * item.Quantity;
                totalAmount += lineTotal;

                orderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    ProductVariantSizeStockId = size.Id,
                    ProductName = product.Name,
                    VariantLabel = variant.Color ?? variant.Sku ?? "Default",
                    SizeLabel = size.SizeLabel,
                    UnitPrice = variant.Price,
                    Quantity = item.Quantity,
                    Subtotal = lineTotal,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                });
            }

            if (errors.Any())
            {
                await transaction.RollbackAsync(cancellationToken);
                return GeneralResult<OrderSummaryDto>.Fail(errors);
            }

            string? aiPhone = null;
            string? aiAddress = null;

            if (!string.IsNullOrWhiteSpace(draft.AiMeta))
            {
                try
                {
                    using var doc = JsonDocument.Parse(draft.AiMeta);
                    if (doc.RootElement.TryGetProperty("customerPhone", out var phoneProp) && phoneProp.ValueKind == JsonValueKind.String)
                        aiPhone = phoneProp.GetString();
                    
                    if (doc.RootElement.TryGetProperty("shippingAddress", out var addressProp) && addressProp.ValueKind == JsonValueKind.String)
                        aiAddress = addressProp.GetString();
                }
                catch { /* Ignore parse errors */ }
            }

            var finalPhone = aiPhone ?? conversation.Customer?.Phone;
            var finalAddress = aiAddress ?? conversation.Customer?.Address;

            var order = new Order
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                CustomerId = conversation.CustomerId,
                ConversationId = conversation.Id,
                OrderNumber = $"ORD-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
                CurrentState = OrderStates.Confirmed,
                TotalAmount = totalAmount,
                Phone = finalPhone,
                ShippingAddress = finalAddress,
                City = conversation.Customer?.City,
                SourceType = confirmedByAi ? OrderSourceTypes.AiExtracted : OrderSourceTypes.Manual,
                ConfirmedByAi = confirmedByAi,
                ConfirmationSent = false,
                CreatedBy = userId,
                UpdatedBy = userId,
                OrderItems = orderItems,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await _unitOfWork.Orders.AddAsync(order);

            // FIX 3: Write collected contact info back to the customer profile, only if empty
            if (confirmedByAi && conversation.Customer != null)
            {
                bool customerUpdated = false;

                if (string.IsNullOrWhiteSpace(conversation.Customer.Phone) && !string.IsNullOrWhiteSpace(finalPhone))
                {
                    var existingCustomerWithPhone = await _unitOfWork.Customers.GetByPhoneAsync(tenantId, finalPhone);
                    if (existingCustomerWithPhone != null && existingCustomerWithPhone.Id != conversation.Customer.Id)
                    {
                        _logger.LogWarning("ConfirmDraftAsync: Cannot update Customer {CustomerId} phone to {AiPhone} because it is already used by Customer {ExistingId}", 
                            conversation.CustomerId, finalPhone, existingCustomerWithPhone.Id);
                    }
                    else
                    {
                        conversation.Customer.Phone = finalPhone;
                        conversation.Customer.PhoneSource = "ai";
                        customerUpdated = true;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(finalPhone) && conversation.Customer.Phone != finalPhone)
                {
                    _logger.LogInformation("ConfirmDraftAsync: Customer {CustomerId} already has phone {ExistingPhone}, ignored AI phone {AiPhone}", 
                        conversation.CustomerId, conversation.Customer.Phone, finalPhone);
                }

                if (string.IsNullOrWhiteSpace(conversation.Customer.Address) && !string.IsNullOrWhiteSpace(finalAddress))
                {
                    conversation.Customer.Address = finalAddress;
                    conversation.Customer.AddressSource = "ai";
                    customerUpdated = true;
                }
                else if (!string.IsNullOrWhiteSpace(finalAddress) && conversation.Customer.Address != finalAddress)
                {
                    _logger.LogInformation("ConfirmDraftAsync: Customer {CustomerId} already has address {ExistingAddress}, ignored AI address {AiAddress}", 
                        conversation.CustomerId, conversation.Customer.Address, finalAddress);
                }

                if (customerUpdated)
                {
                    await _unitOfWork.Customers.UpdateAsync(conversation.Customer);
                }
            }

            var history = new OrderStatusHistory
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                OrderId = order.Id,
                ChangedBy = userId,
                ToStatus = OrderStates.Confirmed,
                Note = "Order confirmed from conversation draft.",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _unitOfWork.OrderStatusHistories.AddAsync(history);

            // Clear draft items and reset AI metadata
            draft.Items = "[]";
            draft.AiMeta = null;
            draft.Source = "manual";
            draft.UpdatedBy = userId;
            draft.UpdatedAt = DateTimeOffset.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);


            var trackingLink = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/TrackOrder/{order.Id}";

            if (order.ConversationId is not null)
            {
                try
                {
                    await _OutboundMessageService.SendAsync(
                        tenantId,
                        (Guid)order.ConversationId,
                        $"Track your order here: {trackingLink}",
                        agentId: null,
                        clientMessageId: Guid.NewGuid(),
                        senderType: MessageSenderTypes.Agent);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send tracking message via conversation {ConvId} for order {OrderId}, falling back to email", order.ConversationId, order.Id);
                    // fall through to email fallback instead of losing the notification entirely
                }
            } else if (!string.IsNullOrWhiteSpace(order.Customer?.Email))
            {
                await _emailService.SendEmailForTrackingOrdernAsync(order.Customer.Email, order.Id);
            }


            //_backgroundJobClient.Enqueue<IOrderNotificationJob>(job =>
            //job.SendTrackingNotificationAsync(
            //    tenantId,
            //    order.Id,
            //    order.ConversationId)); // pass the Guid? through as-is, no cast

            // AI-SYS-07/US-7/AI-03: orders created from an AI order-draft confirmation start life
            // already Confirmed — they never pass through OrderStatusService.UpdateStatusAsync's
            // Received→Confirmed transition, so the AI trigger has to be enqueued here too.
            // Placed AFTER the commit above, so we never enqueue work for a transaction that
            // might still roll back.
            _backgroundJobClient.Enqueue<IAiInsightsJob>(job =>
                job.ProcessAsync(tenantId, order.CustomerId, order.ConversationId, CancellationToken.None));

            // Send notifications safely outside the database transaction
            if (ownerId.HasValue)
            {
                // Deduplicate low stock events per variant so multiple sizes don't fire duplicate notifications
                var distinctLowStockByVariant = lowStockEvents
                    .GroupBy(e => e.variantId)
                    .Select(g => g.First())
                    .ToList();

                foreach (var evt in distinctLowStockByVariant)
                {
                    try
                    {
                        var type = evt.stockQuantity == 0 ? "out_of_stock" : "low_stock";
                        var title = evt.stockQuantity == 0 ? "Out of Stock" : "Low Stock Alert";
                        var message = $"{evt.productName} ({evt.sizeLabel}) stock has reached {evt.stockQuantity}.";
                        await _notificationService.NotifyAsync(
                            tenantId, ownerId.Value, type, title, message, "ProductVariant", evt.variantId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send low stock notification for variant {VariantId}", evt.variantId);
                    }
                }

                try
                {
                    await _notificationService.NotifyAsync(
                        tenantId, ownerId.Value, "new_order",
                        "New order received 🛍️",
                        $"Order #{order.OrderNumber} — EGP {order.TotalAmount:N0}",
                        "order", order.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send new order notification for order {OrderId}", order.Id);
                }
            }

            var summary = new OrderSummaryDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CurrentState = order.CurrentState,
                CustomerName = conversation.Customer?.Name ?? "Unknown",
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };

            return GeneralResult<OrderSummaryDto>.Ok(summary);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to confirm order draft for conversation {ConversationId}", conversationId);
            return GeneralResult<OrderSummaryDto>.Fail(new Error("Exception", "ServerError", "An unexpected error occurred: " + ex.Message));
        }
    }



}