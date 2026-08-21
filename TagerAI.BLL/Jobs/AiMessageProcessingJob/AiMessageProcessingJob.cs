using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TagerAI.BLL.Orchestrators;
using TagerAI.Common.Tenancy;


namespace TagerAI.BLL.Jobs.AiMessageProcessingJob
{
    public class AiMessageProcessingJob : IAiMessageProcessingJob
    {
        private readonly IAiMessageOrchestrator _aiMessageOrchestrator;
        private readonly ICurrentTenantAccessor _currentTenantAccessor;
        private readonly ILogger<AiMessageProcessingJob> _logger;

        public AiMessageProcessingJob(
            IAiMessageOrchestrator aiMessageOrchestrator,
            ICurrentTenantAccessor currentTenantAccessor,
            ILogger<AiMessageProcessingJob> logger)
        {
            _aiMessageOrchestrator = aiMessageOrchestrator;
            _currentTenantAccessor = currentTenantAccessor;
            _logger = logger;
        }


        [Queue("high")]
        [AutomaticRetry(Attempts = 8, DelaysInSeconds = new[] { 1, 2, 4, 8, 16, 30, 30, 30 })]
        // Prevents two Hangfire workers from processing messages for the same conversation
        // concurrently. Without this, parallel executions race on the same Redis history slot,
        // producing non-deterministic history reads. Resource key is scoped per-conversation
        // so different conversations are processed in parallel without any blocking.
        [DisableConcurrentExecution(timeoutInSeconds: 60)]
        public async Task ProcessAsync(Guid tenantId, Guid conversationId, Guid messageId, CancellationToken ct = default)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "AiMessageProcessingJob dequeued: TenantId={TenantId}, ConversationId={ConversationId}, MessageId={MessageId}",
                tenantId, conversationId, messageId);

            try
            {
                // Tenant context MUST be set before hitting any tenant-scoped repository —
                // Hangfire runs this in a fresh DI scope with no ambient tenant.
                using (_currentTenantAccessor.UseTenant(tenantId))
                {
                    await JobTimeoutGuard.RunWithTimeoutAsync(
                        innerCt => _aiMessageOrchestrator.HandleIncomingMessageAsync(tenantId, conversationId, messageId, innerCt),
                        ct, _logger, nameof(AiMessageProcessingJob));
                }
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "AiMessageProcessingJob completed: TenantId={TenantId}, ConversationId={ConversationId}, MessageId={MessageId}, ElapsedMs={ElapsedMs}",
                    tenantId, conversationId, messageId, stopwatch.ElapsedMilliseconds);
            }
          
        }
    }
}
