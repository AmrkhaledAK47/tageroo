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
                        existingItems = JsonSerializer.Deserialize<List<ExtractedOrderItem>>(draft.Items, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new();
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

            // Guard against null AiMeta (e.g. from orchestrator-synthesized results)
            var aiMeta = orderResult.AiMeta;
            draft.AiMeta = JsonSerializer.Serialize(new
            {
                overallConfidence = aiMeta?.OverallConfidence ?? 0,
                items = aiMeta?.Items ?? new List<AiMetaItem>(),
                reply = orderResult.Reply
            });
            draft.UpdatedAt = DateTimeOffset.UtcNow;

            _logger.LogInformation("[US2] Draft contains {Count} valid items", mergedItems.Count);

            _logger.LogInformation("[US2] Saving changes...");
            await _unitOfWork.OrderDrafts.SaveChangesAsync(ct).ConfigureAwait(false);
            await tx.CommitAsync(ct).ConfigureAwait(false);

            _logger.LogInformation("[US2] Draft persisted successfully. DraftId={DraftId}", draft.Id);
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

    /// <summary>
    /// The LLM receives the FULL current cart in its system prompt (injected by OrderAgent)
    /// and returns the FULL desired cart state. Therefore <paramref name="newItems"/> is the
    /// authoritative list. We sanitise it by:
    ///   1. Dropping items with Quantity &lt;= 0 (removals).
    ///   2. Healing Guid.Empty values by carrying forward IDs from <paramref name="existingItems"/>
    ///      when the LLM matched by product name + color + size but lost the GUID.
    ///   3. Deduplicating identical (ProductVariantId + SizeStockId) entries.
    /// </summary>
    private static List<ExtractedOrderItem> MergeDraftItems(List<ExtractedOrderItem> existingItems, List<ExtractedOrderItem> newItems)
    {
        if (newItems == null || newItems.Count == 0)
        {
            return existingItems ?? new();
        }

        // Build a lookup from existing items keyed by normalised name+color+size
        // so we can heal GUIDs the LLM may have dropped.
        var existingLookup = new Dictionary<string, ExtractedOrderItem>(StringComparer.OrdinalIgnoreCase);
        foreach (var ex in existingItems ?? new())
        {
            var key = $"{(ex.ProductName ?? "").Trim()}|{(ex.Color ?? "").Trim()}|{(ex.Size ?? "").Trim()}";
            existingLookup.TryAdd(key, ex);
        }

        var result = new List<ExtractedOrderItem>();
        foreach (var item in newItems)
        {
            // Drop zero/negative quantity items (the LLM set qty 0 to signal removal)
            if (item.Quantity <= 0)
                continue;

            // Sanitise Guid.Empty → null
            if (item.ProductId == Guid.Empty) item.ProductId = null;
            if (item.ProductVariantId == Guid.Empty) item.ProductVariantId = null;
            if (item.SizeStockId == Guid.Empty) item.SizeStockId = null;

            // Heal missing IDs from existing cart items
            var lookupKey = $"{(item.ProductName ?? "").Trim()}|{(item.Color ?? "").Trim()}|{(item.Size ?? "").Trim()}";
            if (existingLookup.TryGetValue(lookupKey, out var match))
            {
                item.ProductId ??= match.ProductId;
                item.ProductVariantId ??= match.ProductVariantId;
                item.SizeStockId ??= match.SizeStockId;
            }

            // Deduplicate by (ProductVariantId + SizeStockId) when both are set
            if (item.ProductVariantId != null && item.SizeStockId != null)
            {
                var dup = result.FirstOrDefault(r =>
                    r.ProductVariantId == item.ProductVariantId &&
                    r.SizeStockId == item.SizeStockId);
                if (dup != null)
                {
                    dup.Quantity += item.Quantity;
                    continue;
                }
            }

            result.Add(item);
        }

        return result;
    }

}
