using Microsoft.Extensions.Logging;

namespace TagerAI.BLL.Jobs;

// Shared helper enforcing SYS-18's "cancel jobs running more than 5 minutes" requirement,
// without depending on any Hangfire-version-specific built-in timeout feature.
public static class JobTimeoutGuard
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(5);

    public static async Task RunWithTimeoutAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct,
        ILogger logger,
        string jobName,
        TimeSpan? timeout = null)
    {
        var effectiveTimeout = timeout ?? DefaultTimeout;

        using var timeoutCts = new CancellationTokenSource(effectiveTimeout);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, timeoutCts.Token);

        try
        {
            await action(linkedCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !ct.IsCancellationRequested)
        {
            // Only log/rethrow as a timeout if OUR timer fired — not if the caller's own
            // cancellation token (e.g. app shutdown) was the actual cause.
            logger.LogError(
                "{JobName} exceeded the {Timeout} timeout and was cancelled.",
                jobName, effectiveTimeout);
            throw;
        }
    }
}