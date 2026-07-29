using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TagerAI.AI.Models.Responses;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Services;

public class OrderDraftPersistenceService : IOrderDraftPersistenceService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OrderDraftPersistenceService> _logger;

    public OrderDraftPersistenceService(
        IUnitOfWork unitOfWork,
        ILogger<OrderDraftPersistenceService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task PersistOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult orderResult,
        CancellationToken ct)
    {
        _logger.LogInformation("[US2] PersistOrderDraft started");
        _logger.LogInformation("[US2] Looking for existing draft...");

        await using var tx = await _unitOfWork.OrderDrafts.BeginTransactionAsync(ct).ConfigureAwait(false);
        try
        {
            var draft = await _unitOfWork.OrderDrafts.GetForUpdateAsync(conversationId, tenantId, ct).ConfigureAwait(false);
            
            List<ExtractedOrderItem> existingItems = new();
            bool isNew = draft is null;

            if (draft is not null)
            {
                _logger.LogInformation("[US2] Existing draft found");

                if (!string.IsNullOrWhiteSpace(draft.Items))
                {
                    try
                    {
                        existingItems = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(draft.Items) ?? new();
                    }
                    catch
                    {
                        // Ignore parse errors on corrupted/legacy data
                    }
                }
            }
            else
            {
                _logger.LogInformation("[US2] No existing draft");

                var conv = await _unitOfWork.OrderDrafts.GetConversationWithCustomerAsync(conversationId, tenantId, ct).ConfigureAwait(false);
                if (conv is null)
                {
                    _logger.LogWarning("OrderDraftPersistenceService: Cannot persist OrderDraft; conversation {ConversationId} not found.", conversationId);
                    return;
                }

                draft = new OrderDraft
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    ConversationId = conversationId,
                    CustomerId = conv.CustomerId,
                    Source = "ai_extracted",
                    CreatedAt = DateTimeOffset.UtcNow
                };

                await _unitOfWork.OrderDrafts.AddAsync(draft, ct).ConfigureAwait(false);
            }

            _logger.LogInformation("[US2] Merging draft items...");
            var mergedItems = MergeDraftItems(existingItems, orderResult.Items ?? new());

            draft.Source = "ai_extracted";
            draft.Items = JsonSerializer.Serialize(mergedItems);
            draft.AiMeta = JsonSerializer.Serialize(new
            {
                overallConfidence = orderResult.AiMeta.OverallConfidence,
                items = orderResult.AiMeta.Items,
                reply = orderResult.Reply
            });
            draft.UpdatedAt = DateTimeOffset.UtcNow;

            _logger.LogInformation("[US2] Draft contains {Count} valid items", mergedItems.Count);

            if (isNew)
            {
                _logger.LogInformation("[US2] Creating draft");
            }
            else
            {
                _logger.LogInformation("[US2] Updating draft");
            }

            _logger.LogInformation("[US2] Saving changes...");
            await _unitOfWork.OrderDrafts.SaveChangesAsync(ct).ConfigureAwait(false);
            await tx.CommitAsync(ct).ConfigureAwait(false);

            _logger.LogInformation("[US2] Draft persisted successfully");
            _logger.LogInformation("[US2] DraftId: {DraftId}", draft.Id);
            _logger.LogInformation("[US2] ConversationId: {ConversationId}", conversationId);
            _logger.LogInformation("[US2] TenantId: {TenantId}", tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "OrderDraftPersistenceService: Failed to persist OrderDraft for Tenant {TenantId}, Conversation {ConversationId}",
                tenantId, conversationId);
            throw;
        }
    }

    private static List<ExtractedOrderItem> MergeDraftItems(List<ExtractedOrderItem> existingItems, List<ExtractedOrderItem> newItems)
    {
        if (newItems == null || newItems.Count == 0)
        {
            return existingItems ?? new();
        }

        var uniqueNewItems = new List<ExtractedOrderItem>();
        foreach (var item in newItems)
        {
            var existingUnique = uniqueNewItems.FirstOrDefault(i =>
                i.ProductId == item.ProductId &&
                i.ProductVariantId == item.ProductVariantId &&
                i.SizeStockId == item.SizeStockId &&
                item.ProductId != null &&
                item.ProductVariantId != null &&
                item.SizeStockId != null);

            if (existingUnique != null)
            {
                existingUnique.Quantity += item.Quantity;
            }
            else
            {
                uniqueNewItems.Add(item);
            }
        }

        return uniqueNewItems.Where(i => i.Quantity > 0).ToList();
    }

}
