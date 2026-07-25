using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace TagerAI.AI.Providers;

public class ScopedChatClientProxy<T> : IChatClient where T : notnull, IChatClient
{
    private readonly IServiceProvider _rootProvider;
    private readonly string _name;

    public ScopedChatClientProxy(IServiceProvider rootProvider, string name)
    {
        _rootProvider = rootProvider;
        _name = name;
    }

    public ChatClientMetadata Metadata => new ChatClientMetadata(_name);

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        using var scope = _rootProvider.CreateScope();
        var agent = scope.ServiceProvider.GetRequiredService<T>();
        return await agent.GetResponseAsync(chatMessages, options, cancellationToken);
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages, 
        ChatOptions? options = null, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var scope = _rootProvider.CreateScope();
        var agent = scope.ServiceProvider.GetRequiredService<T>();
        await foreach (var update in agent.GetStreamingResponseAsync(chatMessages, options, cancellationToken))
        {
            yield return update;
        }
    }

    public void Dispose()
    {
        // Proxy does not manage scoped resource lifetime directly
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        if (serviceType == typeof(IChatClient))
        {
            return this;
        }
        return null;
    }
}
