using System.Reflection;

namespace TagerAI.AI.Prompts;

/// <summary>
/// Loads immutable agent prompts embedded in the TagerAI.AI assembly.
/// Prompt keys use the kebab-case filename without the .prompt.txt suffix.
/// </summary>
public sealed class ResourcePromptProvider : IPromptProvider
{
    private const string ResourceNamespace = "TagerAI.AI.Prompts.Resources";

    private readonly Assembly _assembly = typeof(ResourcePromptProvider).Assembly;
    private readonly Dictionary<string, string> _cache = new(StringComparer.Ordinal);
    private readonly object _lock = new();

    public string GetPrompt(string promptKey)
    {
        if (string.IsNullOrWhiteSpace(promptKey))
        {
            throw new ArgumentException("Prompt key must not be null or whitespace.", nameof(promptKey));
        }

        lock (_lock)
        {
            if (_cache.TryGetValue(promptKey, out var cached))
            {
                return cached;
            }

            var resourceName = $"{ResourceNamespace}.{promptKey}.prompt.txt";
            using var stream = _assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                throw new PromptNotFoundException(promptKey);
            }

            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new PromptNotFoundException(promptKey);
            }

            _cache[promptKey] = content;
            return content;
        }
    }

    public Task<string> GetPromptAsync(string promptKey, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(GetPrompt(promptKey));
    }
}
