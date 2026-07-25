namespace TagerAI.AI.Agents;

public static class AgentServiceKeys
{
    public const string OrchestratorSource = "tagerai:orchestrator";

    public static string Source(string agentName) => $"tagerai:{agentName}";
}
