using Microsoft.Extensions.Logging;
using TagerAI.AI.Agents;
using TagerAI.DAL.Data.Models.CRM.Enums;
using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns persisting the output of MerchantTasksAgent (US-7 + AI-03):
///   - AI-derived behavioral tags -> customer_tag_relations (source = 'ai')
///   - Customer preference facts  -> customer_insights (upsert per key)
///   - Explicit contact-info the customer stated themselves -> Customer.Name/Phone/Address,
///     with per-field Source tracking (manual/ai) so the merchant can see and freely re-edit it.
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

    public async Task RunForCustomerAsync(
     Guid tenantId, Guid customerId, Guid? conversationId = null, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "AiInsightsOrchestrator: Running for Tenant {TenantId}, Customer {CustomerId}, Conversation {ConversationId}",
            tenantId, customerId, conversationId);

        var customer = await _unitOfWork.Customers.GetByIdAsync(tenantId, customerId);
        if (customer is null)
        {
            _logger.LogWarning(
                "AiInsightsOrchestrator: Customer {CustomerId} not found for Tenant {TenantId}. Skipping.",
                customerId, tenantId);
            return;
        }

        var result = await _merchantTasksAgent.AnalyzeCustomerAsync(customerId, conversationId, ct);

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

        var contactFieldsUpdated = 0;

        foreach (var insight in result.Insights)
        {
            if (string.IsNullOrWhiteSpace(insight.Key) || string.IsNullOrWhiteSpace(insight.Value))
            {
                continue;
            }

            // AI-03: contact-info fields get a direct write to Customer, on top of the normal
            // customer_insights upsert below (which stays as a full audit trail either way).
            // The customer's own explicit statement is always the freshest, most trustworthy
            // source — it overwrites even a previous manual merchant edit. The merchant can
            // still edit freely afterward; that just marks the field "manual" again.
            switch (insight.Key)
            {
                case "suggested_name":
                    customer.Name = insight.Value;
                    customer.NameSource = CustomerFieldSources.Ai;
                    contactFieldsUpdated++;
                    break;

                case "suggested_phone":
                    var phoneTaken = await _unitOfWork.Customers.GetByPhoneAsync(tenantId, insight.Value) is { } existingPhoneOwner
                        && existingPhoneOwner.Id != customerId;

                    if (phoneTaken)
                    {
                        _logger.LogWarning(
                            "AiInsightsOrchestrator: Skipped suggested_phone for Customer {CustomerId} — phone {Phone} already belongs to a different customer.",
                            customerId, insight.Value);
                        break; 
                    }

                    customer.Phone = insight.Value;
                    customer.PhoneSource = CustomerFieldSources.Ai;
                    contactFieldsUpdated++;
                    break;

                case "suggested_address":
                    customer.Address = insight.Value;
                    customer.AddressSource = CustomerFieldSources.Ai;
                    contactFieldsUpdated++;
                    break;
            }

            await _unitOfWork.CustomerInsights.UpsertAsync(
                tenantId, customerId, insight.Key, insight.Value, insight.Confidence, ct);
        }
        if (!string.IsNullOrWhiteSpace(result.SuggestedNoteEn) &&
    !string.IsNullOrWhiteSpace(result.SuggestedNoteAr) &&
    customer.NotesSource != CustomerFieldSources.Manual)
        {
            customer.NotesEn = result.SuggestedNoteEn;
            customer.NotesAr = result.SuggestedNoteAr;
            customer.Notes = result.SuggestedNoteEn; 
            customer.NotesSource = CustomerFieldSources.Ai;
            contactFieldsUpdated++;
        }

        // Single commit for this run, per US-7's AC ("One DB commit per MerchantTasksAgent run").
        // This also covers the direct Customer field writes above — same transaction, no partial state.
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "AiInsightsOrchestrator: Persisted {TagCount} tag(s), {InsightCount} insight(s), and updated {ContactFieldCount} contact field(s) for Customer {CustomerId}.",
            result.Tags.Count, result.Insights.Count, contactFieldsUpdated, customerId);
    }
}