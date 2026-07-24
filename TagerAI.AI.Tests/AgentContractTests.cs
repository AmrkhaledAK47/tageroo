using TagerAI.AI.Agents;
using TagerAI.AI.Prompts;

namespace TagerAI.AI.Tests;

public sealed class AgentContractTests
{
    [Fact]
    public void DevUi_agent_ids_match_provider_deployment_keys()
    {
        Assert.Equal(
            ["orchestrator", "order-agent", "customer-reply-agent"],
            AgentNames.DevUiAgents);
    }

    [Theory]
    [InlineData(AgentNames.Orchestrator)]
    [InlineData(AgentNames.Order)]
    [InlineData(AgentNames.CustomerReply)]
    public void Every_devui_agent_has_an_embedded_prompt(string agentName)
    {
        var prompt = new ResourcePromptProvider().GetPrompt(agentName);

        Assert.False(string.IsNullOrWhiteSpace(prompt));
    }
}
