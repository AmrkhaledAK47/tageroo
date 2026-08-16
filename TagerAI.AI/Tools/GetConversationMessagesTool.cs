using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.Json;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models.Messaging.Enums;
using TagerAI.DAL.UnitOfWork;

namespace TagerAI.AI.Tools;

// Read-only, tenant-scoped tool. Returns ONLY the customer's own messages in a conversation —
// never merchant/AI replies — to satisfy AI-03's privacy rule: "only extract data the customer
// has explicitly shared in conversation".
public class GetConversationMessagesTool
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenantAccessor _currentTenantAccessor;
    private readonly ILogger<GetConversationMessagesTool> _logger;

    public GetConversationMessagesTool(
        IUnitOfWork unitOfWork,
        ICurrentTenantAccessor currentTenantAccessor,
        ILogger<GetConversationMessagesTool> logger)
    {
        _unitOfWork = unitOfWork;
        _currentTenantAccessor = currentTenantAccessor;
        _logger = logger;
    }

    [Description("Reads the customer's own messages (not merchant/AI replies) from a conversation. Read-only.")]
    public async Task<string> GetCustomerMessagesAsync(
        [Description("The conversation's unique identifier.")] Guid conversationId,
        CancellationToken ct = default)
    {
        var tenantId = _currentTenantAccessor.TenantId
            ?? throw new InvalidOperationException("Tenant context is required for GetConversationMessagesTool.");

        _logger.LogInformation("GetConversationMessagesTool called for ConversationId: {ConversationId}", conversationId);

        // page=1, pageSize large enough to cover a typical conversation — GetByConversationAsync is
        // already ordered oldest-first for chat display, which also suits chronological analysis here.
        var messages = await _unitOfWork.Messages.GetByConversationAsync(tenantId, conversationId, page: 1, pageSize: 100);

        var customerMessages = messages
            .Where(m => m.SenderType == MessageSenderTypes.Customer)
            .Select(m => new { content = m.Content, sentAt = m.CreatedAt })
            .ToList();

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return JsonSerializer.Serialize(customerMessages, jsonOptions);
    }
}