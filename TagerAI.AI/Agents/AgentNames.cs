namespace TagerAI.AI.Agents;

public static class AgentNames
{
    public const string Orchestrator = "orchestrator";
    public const string Order = "order-agent";
    public const string CustomerReply = "customer-reply-agent";

    public static readonly string[] DevUiAgents =
    [
        Orchestrator,
        Order,
        CustomerReply
    ];
}
