using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Polly;

namespace TagerAI.AI.Providers;

/// <summary>
/// A decorator that wraps an inner <see cref="IEmbeddingGenerator{TInput, TEmbedding}"/> with a Polly <see cref="ResiliencePipeline"/>.
/// </summary>
public sealed class ResilientEmbeddingGenerator<TInput, TEmbedding> : IEmbeddingGenerator<TInput, TEmbedding>
    where TEmbedding : Embedding
{
    private readonly IEmbeddingGenerator<TInput, TEmbedding> _innerGenerator;
    private readonly ResiliencePipeline _pipeline;

    public ResilientEmbeddingGenerator(IEmbeddingGenerator<TInput, TEmbedding> innerGenerator, ResiliencePipeline pipeline)
    {
        _innerGenerator = innerGenerator ?? throw new ArgumentNullException(nameof(innerGenerator));
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
    }

    public void Dispose()
    {
        _innerGenerator.Dispose();
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return serviceType == typeof(ResilientEmbeddingGenerator<TInput, TEmbedding>) ? this : _innerGenerator.GetService(serviceType, serviceKey);
    }

    public async Task<GeneratedEmbeddings<TEmbedding>> GenerateAsync(
        IEnumerable<TInput> values,
        EmbeddingGenerationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        return await _pipeline.ExecuteAsync(async ct =>
        {
            return await _innerGenerator.GenerateAsync(values, options, ct).ConfigureAwait(false);
        }, cancellationToken).ConfigureAwait(false);
    }
}
