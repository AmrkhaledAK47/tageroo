using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.Common.Config;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Tools;

public class SearchActiveProductsTool
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly AiToolsOptions _options;
    private readonly ILogger<SearchActiveProductsTool> _logger;

    public SearchActiveProductsTool(
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor currentTenantAccessor,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        IOptions<AiToolsOptions> options,
        ILogger<SearchActiveProductsTool> logger)
    {
        _unitOfWork = unitOfWork;
        _currentTenantAccessor = currentTenantAccessor;
        _embeddingGenerator = embeddingGenerator;
        _options = options.Value;
        _logger = logger;
    }

    [Description("Search active products by query, with optional exact size and color filters.")]
    public async Task<string> SearchActiveProductsAsync(
        [Description("Fuzzy search term for product name or description.")] string query,
        [Description("Optional exact size label filter (e.g. L, XL, 42).")] string? size = null,
        [Description("Optional exact color filter (e.g. White, Black, Grey).")] string? color = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("SearchActiveProductsTool called with query: {Query}, size: {Size}, color: {Color}", query, size, color);

        var tenantId = _currentTenantAccessor.TenantId;
        if (!tenantId.HasValue)
        {
            if (_options.AllowDevTenantFallback)
            {
                // For local dev/test environment without explicit tenant header, fallback to seeded tenant.
                using (_currentTenantAccessor.SuppressTenantFilter())
                {
                    var tenants = await _unitOfWork.Tenants.GetAllAsync(ct);
                    Guid tenantGuid = Guid.Parse("8fbc1a2a-9e19-4fae-62e9-189bb3c28326");

                    tenantId = tenants
                        .FirstOrDefault(t => t.Id == tenantGuid)
                        ?.Id;
                }
            }
            else
            {
                _logger.LogError("Tenant context is missing and AllowDevTenantFallback is disabled.");
                throw new InvalidOperationException("Tenant context is required for SearchActiveProductsTool when dev fallback is disabled.");
            }
        }

        if (!tenantId.HasValue)
        {
            _logger.LogWarning("No tenant found for product search.");
            return "[]";
        }

        using var scope = _currentTenantAccessor.UseTenant(tenantId.Value);

        var trimmedQuery = query?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedQuery))
        {
            _logger.LogInformation("[US2] Empty query provided to search tool.");
            return "[]";
        }

        // 1. Generate Query Embedding
        _logger.LogInformation("[US2] Generating query embedding");
        var generated = await _embeddingGenerator.GenerateAsync([trimmedQuery], cancellationToken: ct).ConfigureAwait(false);
        var embeddingValue = generated.FirstOrDefault()?.Vector.ToArray();
        if (embeddingValue is null || embeddingValue.Length == 0)
        {
            _logger.LogWarning("SearchActiveProductsTool: Query generation returned empty embedding.");
            return "[]";
        }
        var queryVector = new Pgvector.Vector(embeddingValue);

        // 2. Search Similar product_embeddings
        _logger.LogInformation("[US2] Searching vector index...");
        var candidates = await _unitOfWork.ProductEmbeddings.GetSimilarVariantsAsync(tenantId.Value, queryVector, 10, ct).ConfigureAwait(false);
        _logger.LogInformation("[US2] Top {Count} candidate variants found", candidates.Count);

        if (candidates.Count == 0)
        {
            _logger.LogInformation("[US2] Returning search results");
            return "[]";
        }

        // 3. Exact SQL Resolution
        _logger.LogInformation("[US2] Performing Exact SQL Resolution");
        var variantIds = candidates.Select(c => c.ProductVariantId).ToList();
        var resolvedVariants = await _unitOfWork.ProductVariants.GetVariantsWithProductGraphAsync(tenantId.Value, variantIds, ct).ConfigureAwait(false);
        _logger.LogInformation("[US2] Loaded Product Graph");

        var trimmedSize = size?.Trim();
        var trimmedColor = color?.Trim();
        var matches = new List<SearchProductResult>();

        // Sort resolvedVariants to match the candidate order
        var variantOrder = variantIds.Select((id, index) => new { id, index })
                                     .ToDictionary(x => x.id, x => x.index);
        var sortedVariants = resolvedVariants.OrderBy(v => variantOrder.TryGetValue(v.Id, out var idx) ? idx : int.MaxValue);

        foreach (var variant in sortedVariants)
        {
            var product = variant.Product;
            if (product is null) continue;

            // Exact case-insensitive color filter check (if provided)
            if (!string.IsNullOrWhiteSpace(trimmedColor))
            {
                if (string.IsNullOrWhiteSpace(variant.Color) ||
                    !variant.Color.Equals(trimmedColor, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
            }

            foreach (var stock in variant.SizeStocks)
            {
                // Exact case-insensitive size filter check (if provided)
                if (!string.IsNullOrWhiteSpace(trimmedSize))
                {
                    if (string.IsNullOrWhiteSpace(stock.SizeLabel) ||
                        !stock.SizeLabel.Equals(trimmedSize, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                matches.Add(new SearchProductResult
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductVariantId = variant.Id,
                    Color = variant.Color,
                    Sku = variant.Sku,
                    SizeStockId = stock.Id,
                    Size = stock.SizeLabel,
                    StockQuantity = stock.StockQuantity
                });
            }
        }

        _logger.LogInformation("[US2] Returning search results");
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return JsonSerializer.Serialize(matches, jsonOptions);
    }

    private class SearchProductResult
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string? Color { get; set; }
        public string? Sku { get; set; }
        public Guid SizeStockId { get; set; }
        public string Size { get; set; } = null!;
        public int StockQuantity { get; set; }
    }
}
