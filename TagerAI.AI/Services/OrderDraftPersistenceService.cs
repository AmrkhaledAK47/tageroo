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
        // 1. Filter newItems to only contain valid items (ProductVariantId not null)
        var validNewItems = newItems.Where(i => i.ProductVariantId != null).ToList();

        // 2. Remove duplicate items in the incoming list itself:
        // Group by ProductVariantId & SizeStockId, sum quantities, keep one.
        var uniqueNewItems = new List<ExtractedOrderItem>();
        foreach (var item in validNewItems)
        {
            var existingUnique = uniqueNewItems.FirstOrDefault(i => i.ProductVariantId == item.ProductVariantId && i.SizeStockId == item.SizeStockId);
            if (existingUnique != null)
            {
                existingUnique.Quantity += item.Quantity; // merge quantity
            }
            else
            {
                uniqueNewItems.Add(item);
            }
        }

        // 3. Reconcile existingItems and uniqueNewItems
        var resultList = new List<ExtractedOrderItem>();
        foreach (var i in existingItems)
        {
            if (i.ProductVariantId != null)
            {
                resultList.Add(new ExtractedOrderItem
                {
                    ProductId = i.ProductId,
                    ProductVariantId = i.ProductVariantId,
                    SizeStockId = i.SizeStockId,
                    ProductName = i.ProductName,
                    Color = i.Color,
                    Size = i.Size,
                    Quantity = i.Quantity
                });
            }
        }

        // Group uniqueNewItems by ProductId
        var newGroups = uniqueNewItems.GroupBy(i => i.ProductId).ToList();

        foreach (var group in newGroups)
        {
            var productId = group.Key;
            var newItemsForProduct = group.ToList();

            // Find all existing items for this ProductId
            var existingItemsForProduct = resultList.Where(i => i.ProductId == productId).ToList();

            // Reconcile:
            // For each new item for this product, try to find an exact variant match in the existing items
            var unmatchedNew = new List<ExtractedOrderItem>();
            var matchedExisting = new HashSet<ExtractedOrderItem>();

            foreach (var newItem in newItemsForProduct)
            {
                var match = existingItemsForProduct.FirstOrDefault(i => i.ProductVariantId == newItem.ProductVariantId && i.SizeStockId == newItem.SizeStockId);
                if (match != null)
                {
                    match.Quantity = newItem.Quantity; // Update quantity
                    match.Color = newItem.Color;
                    match.Size = newItem.Size;
                    match.ProductName = newItem.ProductName;
                    matchedExisting.Add(match);
                }
                else
                {
                    unmatchedNew.Add(newItem);
                }
            }

            // For any unmatched new items, we can reuse/replace existing unmatched items for this product
            var unmatchedExisting = existingItemsForProduct.Where(i => !matchedExisting.Contains(i)).ToList();

            for (int i = 0; i < unmatchedNew.Count; i++)
            {
                var newItem = unmatchedNew[i];
                if (i < unmatchedExisting.Count)
                {
                    // Replace variant
                    var existing = unmatchedExisting[i];
                    existing.ProductVariantId = newItem.ProductVariantId;
                    existing.SizeStockId = newItem.SizeStockId;
                    existing.Color = newItem.Color;
                    existing.Size = newItem.Size;
                    existing.Quantity = newItem.Quantity;
                    existing.ProductName = newItem.ProductName;
                }
                else
                {
                    // Add new item
                    resultList.Add(newItem);
                }
            }

            // If we have more unmatchedExisting than unmatchedNew, remove excess because they were replaced/removed
            if (unmatchedExisting.Count > unmatchedNew.Count)
            {
                for (int i = unmatchedNew.Count; i < unmatchedExisting.Count; i++)
                {
                    resultList.Remove(unmatchedExisting[i]);
                }
            }
        }

        // 4. Finally, remove any completely duplicate items in resultList
        var finalUnique = new List<ExtractedOrderItem>();
        foreach (var item in resultList)
        {
            var existingUnique = finalUnique.FirstOrDefault(i => i.ProductVariantId == item.ProductVariantId && i.SizeStockId == item.SizeStockId);
            if (existingUnique != null)
            {
                existingUnique.Quantity = item.Quantity; // overwrite
            }
            else
            {
                finalUnique.Add(item);
            }
        }

        return finalUnique;
    }

}
