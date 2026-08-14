using Microsoft.Extensions.Logging;
using TagerAI.AI.Agents;
using TagerAI.DAL.Data.Models.CRM.Enums;
using Microsoft.EntityFrameworkCore; 
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting the output of MerchantTasksAgent (US-7):
///   - AI-derived behavioral tags -> customer_tag_relations (source = 'ai')
///   - Customer preference facts  -> customer_insights (upsert per key)
/// The agent never writes directly — this orchestrator decides what to persist.
/// </summary>
public class AiInsightsOrchestrator : IAiInsightsOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMerchantTasksAgent _merchantTasksAgent;
    private readonly ILogger<AiInsightsOrchestrator> _logger;

    public AiInsightsOrchestrator(
        IUnitOfWork unitOfWork,
        IMerchantTasksAgent merchantTasksAgent,
        ILogger<AiInsightsOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _merchantTasksAgent = merchantTasksAgent;
        _logger = logger;
    }

    public async Task RunForCustomerAsync(Guid tenantId, Guid customerId, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "AiInsightsOrchestrator: Running for Tenant {TenantId}, Customer {CustomerId}", tenantId, customerId);

        var customer = await _unitOfWork.Customers.GetByIdAsync(tenantId, customerId);
        if (customer is null)
        {
            _logger.LogWarning(
                "AiInsightsOrchestrator: Customer {CustomerId} not found for Tenant {TenantId}. Skipping.",
                customerId, tenantId);
            return;
        }

        var result = await _merchantTasksAgent.AnalyzeCustomerAsync(customerId, ct);

        if (result.Tags.Count == 0 && result.Insights.Count == 0)
        {
            _logger.LogInformation(
                "AiInsightsOrchestrator: MerchantTasksAgent returned nothing for Customer {CustomerId} — no order history or no signal.",
                customerId);
            return;
        }

        foreach (var tag in result.Tags)
        {
            if (string.IsNullOrWhiteSpace(tag.Name))
            {
                continue;
            }

            var tagEntity = await _unitOfWork.CustomerTagRelations.GetOrCreateTagAsync(tenantId, tag.Name, ct);

            await _unitOfWork.CustomerTagRelations.AddRelationIfNotExistsAsync(
                tenantId, customerId, tagEntity.Id, CustomerTagSources.Ai, tag.Confidence, ct);
        }

        foreach (var insight in result.Insights)
        {
            if (string.IsNullOrWhiteSpace(insight.Key) || string.IsNullOrWhiteSpace(insight.Value))
            {
                continue;
            }

            await _unitOfWork.CustomerInsights.UpsertAsync(
                tenantId, customerId, insight.Key, insight.Value, insight.Confidence, ct);
        }

        // Single commit for this run, per US-7's AC ("One DB commit per MerchantTasksAgent run").
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "AiInsightsOrchestrator: Persisted {TagCount} tag(s) and {InsightCount} insight(s) for Customer {CustomerId}.",
            result.Tags.Count, result.Insights.Count, customerId);
    }
}