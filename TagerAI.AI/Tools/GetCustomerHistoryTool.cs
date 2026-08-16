using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.Json;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
namespace TagerAI.AI.Tools;

// Read-only, tenant-scoped tool for MerchantTasksAgent (US-7). Never writes to the DB —
// AiInsightsOrchestrator is the only thing allowed to persist what the agent returns.
public class GetCustomerHistoryTool
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly ILogger<GetCustomerHistoryTool> _logger;

    public GetCustomerHistoryTool(
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor currentTenantAccessor,
        ILogger<GetCustomerHistoryTool> logger)
    {
        _unitOfWork = unitOfWork;
        _currentTenantAccessor = currentTenantAccessor;
        _logger = logger;
    }

    [Description("Reads a customer's past orders and existing behavioral tags for pattern analysis. Read-only.")]
    public async Task<string> GetCustomerHistoryAsync(
        [Description("The customer's unique identifier.")] Guid customerId,
        CancellationToken ct = default)
    {
        var tenantId = _currentTenantAccessor.TenantId
            ?? throw new InvalidOperationException("Tenant context is required for GetCustomerHistoryTool.");

        _logger.LogInformation("GetCustomerHistoryTool called for CustomerId: {CustomerId}", customerId);

        var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(tenantId, customerId, take: 20, ct);
        var tagRelations = await _unitOfWork.CustomerTagRelations.GetByCustomerIdAsync(tenantId, customerId, ct);

        var payload = new
        {
            orderCount = orders.Count,
            orders = orders.Select(o => new
            {
                orderNumber = o.OrderNumber,
                status = o.CurrentState,
                totalAmount = o.TotalAmount,
                createdAt = o.CreatedAt,
                items = o.OrderItems.Select(i => new
                {
                    productName = i.ProductName,
                    variantLabel = i.VariantLabel,
                    sizeLabel = i.SizeLabel,
                    quantity = i.Quantity,
                    unitPrice = i.UnitPrice
                })
            }),
            existingTags = tagRelations.Select(r => new { name = r.Tag.Name, source = r.Source })
        };

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return JsonSerializer.Serialize(payload, jsonOptions);
    }
}