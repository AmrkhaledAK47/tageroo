using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TagerAI.AI.Agents;
using TagerAI.AI.Models.Responses;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.BLL.Orchestrators;

/// <summary>
/// Owns the Sprint 1 live path for AI-driven message handling:
///   OrchestratorAgent (classify) → OrderAgent or CustomerReplyAgent (draft) →
///   GuardrailService (validate) → persist OrderDraft / push inbox notification.
///
/// The orchestrator is the only layer that persists and sends — agents never write
/// directly to the database or trigger a send themselves.
/// </summary>
/// <remarks>
/// Implementation stories: US-1 through US-5 (AI-SYS-01, AI-SYS-02, AI-SYS-03).
/// Registered as Scoped — one instance per incoming webhook request.
/// </remarks>
public class AiMessageOrchestrator : IAiMessageOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AiMessageOrchestrator> _logger;
    private readonly IOrchestratorAgent _orchestratorAgent;
    private readonly IOrderAgent _orderAgent;

    // TODO (AI-SYS-03): inject ICustomerReplyAgent once defined in TagerAI.AI/Agents/.

    // TODO (AI-SYS-01): inject IGuardrailService once defined in TagerAI.AI/Guardrails/.

    public AiMessageOrchestrator(
        IUnitOfWork unitOfWork,
        IOrchestratorAgent orchestratorAgent,
        IOrderAgent orderAgent,
        ILogger<AiMessageOrchestrator> logger)
    {
        _unitOfWork = unitOfWork;
        _orchestratorAgent = orchestratorAgent;
        _orderAgent = orderAgent;
        _logger = logger;
    }

    // TODO (AI-SYS-01): implement HandleIncomingMessageAsync(Guid tenantId,
    //                   Guid conversationId, Guid messageId, CancellationToken ct).
    //                   Signature is deferred until agent interfaces exist so that
    //                   the method signature can match the agent output types exactly.
    public async Task<object> HandleIncomingMessageAsync(System.Collections.Generic.IEnumerable<string> conversationMessages, CancellationToken ct = default)
    {
        var messages = System.Linq.Enumerable.ToList(conversationMessages);
        var lastMessage = messages.Count > 0 ? messages[^1] : string.Empty;

        _logger.LogInformation("Orchestrator received message for classification.");
        
        var classificationResult = await _orchestratorAgent.ClassifyMessageAsync(lastMessage, ct);
        
        _logger.LogInformation("Message classified as {Intent}", classificationResult.Intent);

        if (classificationResult.Intent == TagerAI.AI.Models.Enums.AiIntents.Purchase)
        {
            var chatMessages = new System.Collections.Generic.List<Microsoft.Extensions.AI.ChatMessage>();
            foreach (var msg in messages)
            {
                chatMessages.Add(new Microsoft.Extensions.AI.ChatMessage(Microsoft.Extensions.AI.ChatRole.User, msg));
            }

            var orderResult = await _orderAgent.ExtractOrderAsync(chatMessages, ct);
            return orderResult;
        }

        return classificationResult;
    }

    public async Task<IntentClassificationResult> ClassifyMessageAsync(string customerMessage, CancellationToken ct = default)
    {
        _logger.LogInformation("Orchestrator received message for classification.");
        
        var classificationResult = await _orchestratorAgent.ClassifyMessageAsync(customerMessage, ct);
        
        _logger.LogInformation("Message classified as {Intent}", classificationResult.Intent);

        return classificationResult;
    }
}
