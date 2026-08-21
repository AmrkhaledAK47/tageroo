using Microsoft.Extensions.AI;

namespace TagerAI.AI.Agents;

public interface ITagerAiAgentToolProvider
{
    IReadOnlyList<AITool> GetTools(string agentName);
}

internal sealed class EmptyAgentToolProvider : ITagerAiAgentToolProvider
{
    public IReadOnlyList<AITool> GetTools(string agentName) => [];
}
