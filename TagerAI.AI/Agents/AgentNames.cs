namespace TagerAI.AI.Agents;

public static class AgentNames
{
    public const string Orchestrator = "orchestrator";
    public const string Order = "order-agent";
    public const string CustomerReply = "customer-reply-agent";
    public const string MockInbox = "mock-inbox-agent";
    public const string MerchantTasks = "merchant-tasks-agent";
    public static readonly string[] DevUiAgents =
    [
        MockInbox,
        Orchestrator,
        Order,
        CustomerReply
    ];
}
