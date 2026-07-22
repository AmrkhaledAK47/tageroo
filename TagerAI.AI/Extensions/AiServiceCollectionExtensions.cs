using Microsoft.Extensions.DependencyInjection;
using TagerAI.AI.Prompts;

namespace TagerAI.AI.Extensions;

/// <summary>
/// DI registration helpers for the TagerAI.AI library.
///
/// IMPORTANT — this class is intentionally minimal for the scaffolding story (AI-SYS-00).
/// The full <c>AddTagerAiServices()</c> extension that wires keyed <c>IChatClient</c>
/// instances, all agents, tools, guardrails, and embeddings is built in AI-SYS-01.
/// Add registrations here as each subsequent story lands — do not scatter
/// <c>AddSingleton</c>/<c>AddScoped</c> calls across the API project.
/// </summary>
public static class AiServiceCollectionExtensions
{
    /// <summary>
    /// Registers the core TagerAI AI services.
    /// Call this from the API/AppHost's DI setup: <c>services.AddTagerAiServices();</c>
    /// </summary>
    public static IServiceCollection AddTagerAiServices(this IServiceCollection services)
    {
        // IPromptProvider is safe as Singleton — embedded resource content
        // is immutable for the process lifetime and ResourcePromptProvider
        // caches reads internally.
        services.AddSingleton<IPromptProvider, ResourcePromptProvider>();

        // ── Future registrations added here per story ────────────────────────
        // AI-SYS-01: keyed IChatClient per agent, OrchestratorAgent, GuardrailService
        // AI-SYS-02: OrderAgent, SearchActiveProductsTool
        // AI-SYS-03: CustomerReplyAgent
        // AI-SYS-04: IEmbeddingService, PgVectorEmbeddingService
        // AI-SYS-07: MerchantTasksAgent, GetCustomerHistoryTool
        // AI-SYS-08: MemoryAgent, GetConversationMessagesTool
        // ─────────────────────────────────────────────────────────────────────

        return services;
    }
}
