namespace TagerAI.AI.Prompts;

/// <summary>
/// Thrown by <see cref="ResourcePromptProvider"/> when a requested prompt key
/// has no matching embedded resource. Using a typed exception lets callers
/// distinguish a configuration/deployment error from any other I/O failure.
/// </summary>
public sealed class PromptNotFoundException : Exception
{
    public string PromptKey { get; }

    public PromptNotFoundException(string promptKey)
        : base($"No embedded prompt resource found for key '{promptKey}'. "
             + $"Expected an embedded resource named '{promptKey}.prompt.txt' "
             + $"inside the TagerAI.AI assembly.")
    {
        PromptKey = promptKey;
    }

    public PromptNotFoundException(string promptKey, Exception inner)
        : base($"No embedded prompt resource found for key '{promptKey}'. "
             + $"Expected an embedded resource named '{promptKey}.prompt.txt' "
             + $"inside the TagerAI.AI assembly.", inner)
    {
        PromptKey = promptKey;
    }
}
