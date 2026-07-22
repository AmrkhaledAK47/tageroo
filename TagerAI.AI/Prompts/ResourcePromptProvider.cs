using System.Reflection;

namespace TagerAI.AI.Prompts;

/// <summary>
/// Loads agent system-prompt text from files embedded inside the TagerAI.AI assembly.
///
/// KEY → FILENAME CONVENTION (do not invent alternatives):
///   A prompt key is the filename without extension, using kebab-case.
///   The resolved embedded-resource name is:
///       TagerAI.AI.Prompts.Resources.{key}.prompt.txt
///   Examples:
///       "orchestrator"            → orchestrator.prompt.txt
///       "order-agent"             → order-agent.prompt.txt
///       "customer-reply-agent"    → customer-reply-agent.prompt.txt
///       "merchant-tasks-agent"    → merchant-tasks-agent.prompt.txt
///       "memory-agent"            → memory-agent.prompt.txt
///
/// EMBEDDING:
///   Each .prompt.txt file must be declared as <EmbeddedResource> in TagerAI.AI.csproj.
///   They are NOT copied to the output directory — the text ships inside the DLL so
///   it can never go missing at deploy time.
///
/// CACHING:
///   Prompt content is cached in-memory after the first read because embedded resources
///   are static for the lifetime of the process. Safe to register as Singleton.
/// </summary>
public sealed class ResourcePromptProvider : IPromptProvider
{
    // Embedded resource names use dots, not path separators.
    // MSBuild maps Prompts/Resources/foo.prompt.txt → TagerAI.AI.Prompts.Resources.foo.prompt.txt
    private const string ResourceNamespace = "TagerAI.AI.Prompts.Resources";

    private readonly Assembly _assembly = typeof(ResourcePromptProvider).Assembly;

    // Simple in-process cache — content is immutable for the process lifetime.
    private readonly Dictionary<string, string> _cache = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _lock = new(1, 1);

    /// <inheritdoc/>
    /// <remarks>
    /// Prompt key must follow the kebab-case convention documented on this class.
    /// </remarks>
    /// <exception cref="PromptNotFoundException">
    /// Thrown when no embedded resource matches <paramref name="promptKey"/>.
    /// </exception>
    public async Task<string> GetPromptAsync(string promptKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(promptKey))
            throw new ArgumentException("Prompt key must not be null or whitespace.", nameof(promptKey));

        // Fast path — already cached.
        if (_cache.TryGetValue(promptKey, out var cached))
            return cached;

        await _lock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // Double-check inside the lock.
            if (_cache.TryGetValue(promptKey, out cached))
                return cached;

            var resourceName = $"{ResourceNamespace}.{promptKey}.prompt.txt";
            using var stream = _assembly.GetManifestResourceStream(resourceName);

            if (stream is null)
            {
                // Surface all known resource names to make diagnosing typos easy.
                var available = string.Join(", ", _assembly.GetManifestResourceNames());
                throw new PromptNotFoundException(promptKey);
            }

            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync(ct).ConfigureAwait(false);

            _cache[promptKey] = content;
            return content;
        }
        finally
        {
            _lock.Release();
        }
    }
}
