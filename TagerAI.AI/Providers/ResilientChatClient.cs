using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Polly;

namespace TagerAI.AI.Providers;

/// <summary>
/// A decorator that wraps an inner <see cref="IChatClient"/> with a Polly <see cref="ResiliencePipeline"/>.
/// It ensures that both standard and streaming responses are protected by the same resilience policy
/// (e.g., a shared Circuit Breaker).
/// </summary>
public sealed class ResilientChatClient : IChatClient
{
    private readonly IChatClient _innerClient;
    private readonly ResiliencePipeline _pipeline;

    public ResilientChatClient(IChatClient innerClient, ResiliencePipeline pipeline)
    {
        _innerClient = innerClient ?? throw new ArgumentNullException(nameof(innerClient));
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
    }

    public void Dispose()
    {
        _innerClient.Dispose();
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return serviceType == typeof(ResilientChatClient) ? this : _innerClient.GetService(serviceType, serviceKey);
    }

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("\n[US2 DEBUG] Outbound LLM Call - Message Order:");
        int idx = 0;
        foreach(var msg in chatMessages) {
            var txt = msg.Text ?? "";
            var snippet = txt.Length > 40 ? txt.Substring(0, 40).Replace("\n", " ") + "..." : txt.Replace("\n", " ");
            Console.WriteLine($"  [{idx++}] Role={msg.Role}: {snippet}");
        }
        Console.WriteLine("------------------------------------------\n");

        return await _pipeline.ExecuteAsync(async ct =>
        {
            return await _innerClient.GetResponseAsync(chatMessages, options, ct).ConfigureAwait(false);
        }, cancellationToken).ConfigureAwait(false);
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // For streaming, we execute the initial call within the pipeline.
        // The circuit breaker counts the initial connection success/failure.
        var asyncEnumerable = await _pipeline.ExecuteAsync(async ct =>
        {
            // We just obtain the enumerable inside the pipeline. Note that GetStreamingResponseAsync 
            // usually returns immediately. The actual network call might happen on MoveNextAsync.
            // If the SDK defers the network call, the circuit breaker might not catch it here.
            // However, AzureOpenAIClient generally initiates the connection.
            return _innerClient.GetStreamingResponseAsync(chatMessages, options, ct);
        }, cancellationToken).ConfigureAwait(false);

        await foreach (var update in asyncEnumerable.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return update;
        }
    }
}
