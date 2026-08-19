namespace TagerAI.AI.Caching;

/// <summary>
/// One shared Redis session per (tenantId, conversationId), used by all three live agents
/// (OrchestratorAgent, OrderAgent, CustomerReplyAgent).
/// TTL = <see cref="TagerAI.Common.Config.AiSessionCacheOptions.TimeToLiveMinutes"/> (locked at 1440 = 24 h).
/// Redis key expiry after 24 h IS the "new vs. stale conversation" distinction — no extra staleness
/// check is performed.
/// </summary>
public sealed record AiSessionSnapshot(
    Guid TenantId,
    Guid ConversationId,
    IReadOnlyList<AiSessionMessage> Messages,
    CustomerContextSummary CustomerContext,
    DateTimeOffset UpdatedAt);

/// <summary>
/// Role-scoped message entry that maps directly to <see cref="Microsoft.Extensions.AI.ChatMessage"/>.
/// Role values align with <see cref="Microsoft.Extensions.AI.ChatRole"/> string constants:
/// "user", "assistant", "tool".
/// </summary>
public sealed record AiSessionMessage(string Role, string Content);

/// <summary>
/// Lightweight customer/order context block loaded once per conversation on cache-miss.
/// Built from cheaply available repository data (no extra DB methods needed):
/// <list type="bullet">
///   <item><see cref="CustomerName"/> — from <c>Customer.Name</c></item>
///   <item><see cref="TotalOrders"/> — from <c>Customer.TotalOrders</c> (stored counter)</item>
///   <item><see cref="CustomerTier"/> — derived in-process from <c>TotalOrders</c> (VIP ≥ 5)</item>
///   <item><see cref="RecentOrdersSummary"/> — short text built from the conversation's last order,
///     if any, loaded via <c>IOrderDraftRepository.GetConversationWithCustomerAsync</c>
///     which already exists.</item>
/// </list>
/// Injected as a system-prompt prefix so the model sees it as context, not as chat history.
/// </summary>
public sealed record CustomerContextSummary(
    string? CustomerName,
    int TotalOrders,
    string CustomerTier,
    string? RecentOrdersSummary,
    string? Phone,
    string? ShippingAddress)
{
    /// <summary>Formats the summary into a concise system-prompt paragraph.</summary>
    public string ToContextString()
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("Customer context: ");

        if (!string.IsNullOrWhiteSpace(CustomerName))
            sb.Append($"Name = {CustomerName}. ");
            
        if (!string.IsNullOrWhiteSpace(Phone))
            sb.Append($"Phone on file = {Phone}. ");
            
        if (!string.IsNullOrWhiteSpace(ShippingAddress))
            sb.Append($"Address on file = {ShippingAddress}. ");

        sb.Append($"Tier = {CustomerTier}. Total confirmed orders = {TotalOrders}. ");

        if (!string.IsNullOrWhiteSpace(RecentOrdersSummary))
            sb.Append($"Recent order: {RecentOrdersSummary}");

        return sb.ToString().TrimEnd();
    }
}
