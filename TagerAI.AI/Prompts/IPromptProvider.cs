namespace TagerAI.AI.Prompts;

/// <summary>
/// Abstraction for loading agent system-prompt text.
/// Every agent calls this at construction/invocation time to retrieve its prompt.
/// </summary>
public interface IPromptProvider
{
    string GetPrompt(string promptKey);

    /// <summary>
    /// Returns the full text of the prompt identified by <paramref name="promptKey"/>.
    /// </summary>
    /// <param name="promptKey">
    /// The key maps directly to the filename without extension inside Prompts/Resources/.
    /// Convention: use the agent's kebab-case name, e.g. "orchestrator", "order-agent",
    /// "customer-reply-agent", "merchant-tasks-agent", "memory-agent".
    /// See <see cref="ResourcePromptProvider"/> for the exact resolution algorithm.
    /// </param>
    /// <param name="ct">Optional cancellation token.</param>
    /// <returns>The raw prompt text, never null or empty.</returns>
    /// <exception cref="PromptNotFoundException">
    /// Thrown when no embedded resource matches <paramref name="promptKey"/>.
    /// </exception>
    Task<string> GetPromptAsync(string promptKey, CancellationToken ct = default);
}
