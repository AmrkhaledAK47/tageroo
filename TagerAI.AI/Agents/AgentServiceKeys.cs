namespace TagerAI.AI.Agents;

public static class AgentServiceKeys
{
    public const string OrchestratorSource = "tagerai:orchestrator";
    public const string OrderSource = "tagerai:order-agent";
    public const string CustomerReplySource = "tagerai:customer-reply-agent";

    public static string Source(string agentName) => $"tagerai:{agentName}";
}
