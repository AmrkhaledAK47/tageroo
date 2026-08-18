using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.AI.Models.Responses;
using TagerAI.Common.Config;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Guardrails;

public class GuardrailService : IGuardrailService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly GuardrailOptions _options;
    private readonly ILogger<GuardrailService> _logger;
    private readonly List<Regex> _compiledBlacklist;

    public GuardrailService(
        IUnitOfWork unitOfWork,
        IOptions<GuardrailOptions> options,
        ILogger<GuardrailService> logger)
    {
        _unitOfWork = unitOfWork;
        _options = options.Value;
        _logger = logger;
        _compiledBlacklist = _options.BlacklistedPhrases
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => new Regex(p, RegexOptions.IgnoreCase | RegexOptions.Compiled))
            .ToList();
    }

    public async Task<GuardrailResult<OrderExtractionResult>> CheckOrderDraftAsync(
        Guid tenantId,
        Guid conversationId,
        OrderExtractionResult result,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(result);

        // 1. Blacklist Check (ALWAYS runs against result.Reply.Text regardless of IsOrderComplete)
        var replyText = result.Reply?.Text ?? string.Empty;
        if (IsBlacklisted(replyText, out var matchedPattern))
        {
            var reason = $"Blacklisted phrase pattern matched: '{matchedPattern}' in response text.";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
            return new GuardrailResult<OrderExtractionResult>
            {
                Outcome = GuardrailOutcome.Block,
                Reason = reason,
                Data = result
            };
        }

        // 2. In-Progress Order Check (If IsOrderComplete is false, pass partial draft)
        if (result.Reply?.IsOrderComplete != true)
        {
            var reason = "Order draft is in-progress (IsOrderComplete=false); passed without full completion gate.";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Pass, reason);
            return new GuardrailResult<OrderExtractionResult>
            {
                Outcome = GuardrailOutcome.Pass,
                Reason = reason,
                Data = result
            };
        }

        // 3. Full Gate: Defense-in-depth structural check for IsOrderComplete=true
        foreach (var item in result.Items)
        {
            if (!item.ProductId.HasValue || !item.ProductVariantId.HasValue || !item.SizeStockId.HasValue)
            {
                var reason = $"Item '{item.ProductName}' is missing required structural IDs (ProductId, ProductVariantId, or SizeStockId) despite IsOrderComplete=true.";
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                return new GuardrailResult<OrderExtractionResult>
                {
                    Outcome = GuardrailOutcome.Block,
                    Reason = reason,
                    Data = result
                };
            }
        }

        if (string.IsNullOrWhiteSpace(result.CustomerPhone) || string.IsNullOrWhiteSpace(result.ShippingAddress))
        {
            var reason = "Order draft is missing required global fields (CustomerPhone or ShippingAddress) despite IsOrderComplete=true.";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
            return new GuardrailResult<OrderExtractionResult>
            {
                Outcome = GuardrailOutcome.Block,
                Reason = reason,
                Data = result
            };
        }

        // 4. Overall Confidence Threshold Check
        if (result.AiMeta != null && result.AiMeta.OverallConfidence < _options.MinConfidenceThreshold)
        {
            var reason = $"Overall extraction confidence ({result.AiMeta.OverallConfidence}) is below minimum threshold ({_options.MinConfidenceThreshold}).";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Flag, reason);
            return new GuardrailResult<OrderExtractionResult>
            {
                Outcome = GuardrailOutcome.Flag,
                Reason = reason,
                Data = result
            };
        }

        // 5. Catalog Cross-Check
        foreach (var item in result.Items)
        {
            var catalogCheck = await VerifyCatalogItemAsync(
                tenantId,
                item.ProductId!.Value,
                item.ProductVariantId!.Value,
                item.SizeStockId!.Value,
                item.Quantity,
                cancellationToken).ConfigureAwait(false);

            if (!catalogCheck.IsValid)
            {
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, catalogCheck.Reason);
                return new GuardrailResult<OrderExtractionResult>
                {
                    Outcome = GuardrailOutcome.Block,
                    Reason = catalogCheck.Reason,
                    Data = result
                };
            }
        }

        var passReason = "Order draft passed all deterministic guardrail checks.";
        LogDecision(tenantId, conversationId, GuardrailOutcome.Pass, passReason);
        return new GuardrailResult<OrderExtractionResult>
        {
            Outcome = GuardrailOutcome.Pass,
            Reason = passReason,
            Data = result
        };
    }

    public async Task<GuardrailResult<CustomerReplyResult>> CheckReplyAsync(
        Guid tenantId,
        Guid conversationId,
        CustomerReplyResult result,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(result);

        // 1. Blacklist Check
        if (IsBlacklisted(result.Text, out var matchedPattern))
        {
            var reason = $"Blacklisted phrase pattern matched: '{matchedPattern}' in customer reply text.";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
            return new GuardrailResult<CustomerReplyResult>
            {
                Outcome = GuardrailOutcome.Block,
                Reason = reason,
                Data = result
            };
        }

        // 2. Confidence Threshold Check
        if (result.Confidence < _options.MinConfidenceThreshold)
        {
            var reason = $"Customer reply confidence ({result.Confidence}) is below minimum threshold ({_options.MinConfidenceThreshold}).";
            LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
            return new GuardrailResult<CustomerReplyResult>
            {
                Outcome = GuardrailOutcome.Block,
                Reason = reason,
                Data = result
            };
        }

        // 3. Catalog Claim Verification (if a specific product was claimed)
        if (result.ClaimedProductVariantId.HasValue && result.ClaimedProductId.HasValue)
        {
            var product = await _unitOfWork.Products
                .GetByIdWithVariantsAsync(tenantId, result.ClaimedProductId.Value)
                .ConfigureAwait(false);

            if (product is null)
            {
                var reason = $"Claimed product ID {result.ClaimedProductId.Value} does not exist or is inactive.";
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                return new GuardrailResult<CustomerReplyResult> { Outcome = GuardrailOutcome.Block, Reason = reason, Data = result };
            }

            var variant = product.Variants.FirstOrDefault(v => v.Id == result.ClaimedProductVariantId.Value);
            if (variant is null)
            {
                var reason = $"Claimed variant ID {result.ClaimedProductVariantId.Value} not found under Product {result.ClaimedProductId.Value}.";
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                return new GuardrailResult<CustomerReplyResult> { Outcome = GuardrailOutcome.Block, Reason = reason, Data = result };
            }

            if (result.ClaimedPrice.HasValue && variant.Price != result.ClaimedPrice.Value)
            {
                var reason = $"Claimed price {result.ClaimedPrice.Value} does not match variant actual price {variant.Price}.";
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                return new GuardrailResult<CustomerReplyResult> { Outcome = GuardrailOutcome.Block, Reason = reason, Data = result };
            }

            if (result.ClaimedInStock.HasValue)
            {
                bool actualInStock = variant.SizeStocks.Any(s => s.StockQuantity > 0);
                if (result.ClaimedInStock.Value != actualInStock)
                {
                    var reason = $"Claimed in-stock status ({result.ClaimedInStock.Value}) does not match actual stock status ({actualInStock}).";
                    LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                    return new GuardrailResult<CustomerReplyResult> { Outcome = GuardrailOutcome.Block, Reason = reason, Data = result };
                }
            }
        }
        else if (result.ClaimedProductId.HasValue)
        {
            var product = await _unitOfWork.Products
                .GetByIdWithVariantsAsync(tenantId, result.ClaimedProductId.Value)
                .ConfigureAwait(false);

            if (product is null)
            {
                var reason = $"Claimed product ID {result.ClaimedProductId.Value} does not exist or is inactive.";
                LogDecision(tenantId, conversationId, GuardrailOutcome.Block, reason);
                return new GuardrailResult<CustomerReplyResult>
                {
                    Outcome = GuardrailOutcome.Block,
                    Reason = reason,
                    Data = result
                };
            }
        }

        var passReason = "Customer reply passed all deterministic guardrail checks.";
        LogDecision(tenantId, conversationId, GuardrailOutcome.Pass, passReason);
        return new GuardrailResult<CustomerReplyResult>
        {
            Outcome = GuardrailOutcome.Pass,
            Reason = passReason,
            Data = result
        };
    }

    // ── Helper Methods ────────────────────────────────────────────────────────

    private bool IsBlacklisted(string text, out string matchedPattern)
    {
        matchedPattern = string.Empty;
        if (string.IsNullOrWhiteSpace(text)) return false;

        foreach (var regex in _compiledBlacklist)
        {
            if (regex.IsMatch(text))
            {
                matchedPattern = regex.ToString();
                return true;
            }
        }

        return false;
    }

    private async Task<(bool IsValid, string Reason)> VerifyCatalogItemAsync(
        Guid tenantId,
        Guid productId,
        Guid variantId,
        Guid sizeStockId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products
            .GetByIdWithVariantsAsync(tenantId, productId)
            .ConfigureAwait(false);

        if (product is null)
        {
            return (false, $"Catalog verification failed: Product {productId} not found for tenant {tenantId}.");
        }

        var variant = product.Variants.FirstOrDefault(v => v.Id == variantId);
        if (variant is null)
        {
            return (false, $"Catalog verification failed: ProductVariant {variantId} not found under Product {productId}.");
        }

        var stock = variant.SizeStocks.FirstOrDefault(s => s.Id == sizeStockId);
        if (stock is null)
        {
            return (false, $"Catalog verification failed: SizeStock {sizeStockId} not found under ProductVariant {variantId}.");
        }

        if (stock.StockQuantity < quantity)
        {
            return (false, $"Catalog verification failed: SizeStock {sizeStockId} has insufficient stock quantity ({stock.StockQuantity} available, requested {quantity}).");
        }

        return (true, string.Empty);
    }

    private void LogDecision(Guid tenantId, Guid conversationId, GuardrailOutcome outcome, string reason)
    {
        _logger.LogInformation(
            "Guardrail decision for Tenant {TenantId}, Conversation {ConversationId}: Outcome={Outcome}, Reason='{Reason}'",
            tenantId, conversationId, outcome, reason);
    }
}
