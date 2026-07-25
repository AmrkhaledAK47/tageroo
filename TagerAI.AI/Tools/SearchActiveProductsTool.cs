using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Tools;

public class SearchActiveProductsTool
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly ILogger<SearchActiveProductsTool> _logger;

    public SearchActiveProductsTool(
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor currentTenantAccessor,
        ILogger<SearchActiveProductsTool> logger)
    {
        _unitOfWork = unitOfWork;
        _currentTenantAccessor = currentTenantAccessor;
        _logger = logger;
    }

    [Description("Search active products by name or criteria.")]
    public async Task<string> SearchActiveProductsAsync(string query, CancellationToken ct = default)
    {
        _logger.LogInformation("SearchActiveProductsTool called with query: {Query}", query);

        var tenantId = _currentTenantAccessor.TenantId;
        if (!tenantId.HasValue)
        {
            // For development/test endpoint which runs anonymously, try to resolve a tenant.
            using (_currentTenantAccessor.SuppressTenantFilter())
            {
                var tenants = await _unitOfWork.Tenants.GetAllAsync(ct);
                var targetTenantId = TagerAI.DAL.Data.SeedData.SeedIds.Id("tenant-b");
                if (tenants.Any(t => t.Id == targetTenantId))
                {
                    tenantId = targetTenantId;
                }
                else
                {
                    tenantId = tenants.FirstOrDefault()?.Id;
                }
            }
        }

        if (!tenantId.HasValue)
        {
            _logger.LogWarning("No tenant found for product search.");
            return "[]";
        }

        using var scope = _currentTenantAccessor.UseTenant(tenantId.Value);
        var products = await _unitOfWork.Products.GetActiveCatalogForTenantAsync(tenantId.Value);

        if (string.IsNullOrWhiteSpace(query))
        {
            return "[]";
        }

        var searchTerms = query.Split(new[] { ' ', ',', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim().ToLower())
            .ToList();

        var matches = new List<SearchProductResult>();

        foreach (var product in products)
        {
            foreach (var variant in product.Variants)
            {
                foreach (var stock in variant.SizeStocks)
                {
                    bool allTermsMatch = true;
                    
                    var productText = (product.Name + " " + (product.Description ?? string.Empty)).ToLower();
                    var variantText = ((variant.Color ?? string.Empty) + " " + (variant.Sku ?? string.Empty) + " " + (variant.Description ?? string.Empty)).ToLower();
                    var stockText = stock.SizeLabel.ToLower();

                    var combinedText = $"{productText} {variantText} {stockText}";

                    foreach (var term in searchTerms)
                    {
                        if (!combinedText.Contains(term))
                        {
                            allTermsMatch = false;
                            break;
                        }
                    }

                    if (allTermsMatch)
                    {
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
        }

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return JsonSerializer.Serialize(matches, options);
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
