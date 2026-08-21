using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.AI;
using TagerAI.AI.Agents;
using TagerAI.AI.Caching;

namespace TagerAI.API.DevTools;

public sealed class ReplayAgentToolProvider : ITagerAiAgentToolProvider
{
    private static readonly IReadOnlyDictionary<string, string> Scenarios =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["order-classification"] = "order-classification.json",
            ["order-handling"] = "order-handling.json",
            ["customer-reply"] = "customer-reply.json"
        };

    private readonly IAiSessionCache _sessionCache;
    private readonly Assembly _assembly = typeof(ReplayAgentToolProvider).Assembly;
    private readonly AIFunction _loadReplayTranscript;

    public ReplayAgentToolProvider(IAiSessionCache sessionCache)
    {
        _sessionCache = sessionCache;
        _loadReplayTranscript = AIFunctionFactory.Create(
            LoadReplayTranscriptAsync,
            name: "load_replay_transcript",
            description: "Loads one sanitized, allow-listed conversation transcript for local agent testing.");
    }

    public IReadOnlyList<AITool> GetTools(string agentName) => [_loadReplayTranscript];

    [Description("Loads a sanitized transcript by scenario name.")]
    private async Task<string> LoadReplayTranscriptAsync(
        [Description("One of: order-classification, order-handling, customer-reply.")]
        string scenarioName,
        CancellationToken cancellationToken)
    {
        if (!Scenarios.TryGetValue(scenarioName, out var fileName))
        {
            throw new ArgumentException("Unknown replay scenario.", nameof(scenarioName));
        }

        var fixture = await ReadFixtureAsync(fileName, cancellationToken).ConfigureAwait(false);
        var cached = await _sessionCache
            .GetAsync(fixture.TenantId, fixture.ConversationId, cancellationToken)
            .ConfigureAwait(false);

        if (cached is null)
        {
            cached = new AiSessionSnapshot(
                fixture.TenantId,
                fixture.ConversationId,
                fixture.Messages,
                new CustomerContextSummary(null, 0, "new", null, null, null),
                DateTimeOffset.UtcNow);
            await _sessionCache.SetAsync(cached, cancellationToken).ConfigureAwait(false);
        }

        return string.Join(
            Environment.NewLine,
            cached.Messages.Select(message => $"{message.Role}: {message.Content}"));
    }

    private async Task<ReplayFixture> ReadFixtureAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        var resourceName = $"TagerAI.API.DevTools.SeedData.{fileName}";
        await using var stream = _assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Replay fixture '{fileName}' is unavailable.");

        return await JsonSerializer.DeserializeAsync<ReplayFixture>(
                stream,
                new JsonSerializerOptions(JsonSerializerDefaults.Web),
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Replay fixture '{fileName}' is invalid.");
    }

    private sealed record ReplayFixture(
        Guid TenantId,
        Guid ConversationId,
        IReadOnlyList<AiSessionMessage> Messages);
}

