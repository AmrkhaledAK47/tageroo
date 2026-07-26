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
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Tools;

public class SearchActiveProductsTool
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly AiToolsOptions _options;
    private readonly ILogger<SearchActiveProductsTool> _logger;

    public SearchActiveProductsTool(
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor currentTenantAccessor,
        IOptions<AiToolsOptions> options,
        ILogger<SearchActiveProductsTool> logger)
    {
        _unitOfWork = unitOfWork;
        _currentTenantAccessor = currentTenantAccessor;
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
                    //var targetTenantId = TagerAI.DAL.Data.SeedData.SeedIds.Id("tenant-b");
                    //if (tenants.Any(t => t.Id == targetTenantId))
                    //{
                    //    tenantId = targetTenantId;
                    //}
                    //else
                    //{
                        Guid tenantGuid = Guid.Parse("8fbc1a2a-9e19-4fae-62e9-189bb3c28326");

                        tenantId = tenants
                            .FirstOrDefault(t => t.Id == tenantGuid)
                            ?.Id;
                    //}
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
        var products = await _unitOfWork.Products.GetActiveCatalogForTenantAsync(tenantId.Value);

        var trimmedQuery = query?.Trim() ?? string.Empty;
        var trimmedSize = size?.Trim();
        var trimmedColor = color?.Trim();

        var searchTerms = string.IsNullOrWhiteSpace(trimmedQuery)
            ? Array.Empty<string>()
            : trimmedQuery.Split(new[] { ' ', ',', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim().ToLower())
                .ToArray();

        var matches = new List<SearchProductResult>();

        foreach (var product in products)
        {
            foreach (var variant in product.Variants)
            {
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

                    // General fuzzy search terms check
                    if (searchTerms.Length > 0)
                    {
                        var productText = (product.Name + " " + (product.Description ?? string.Empty)).ToLower();
                        var variantText = ((variant.Color ?? string.Empty) + " " + (variant.Sku ?? string.Empty) + " " + (variant.Description ?? string.Empty)).ToLower();
                        var stockText = stock.SizeLabel.ToLower();
                        var combinedText = $"{productText} {variantText} {stockText}";

                        bool allTermsMatch = true;
                        foreach (var term in searchTerms)
                        {
                            if (!combinedText.Contains(term))
                            {
                                allTermsMatch = false;
                                break;
                            }
                        }

                        if (!allTermsMatch)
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
        }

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
