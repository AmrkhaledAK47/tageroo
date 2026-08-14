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

       
       
        [AutomaticRetry(Attempts = 8, DelaysInSeconds = new[] { 1, 2, 4, 8, 16, 30, 30, 30 })]
        public async Task ProcessAsync(
            Guid tenantId,
            Guid conversationId,
            Guid messageId,
            CancellationToken ct = default)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "AiMessageProcessingJob dequeued: TenantId={TenantId}, ConversationId={ConversationId}, MessageId={MessageId}",
                tenantId, conversationId, messageId);

            try
            {
                using (_currentTenantAccessor.UseTenant(tenantId))

                {
                    await _aiMessageOrchestrator
                        .HandleIncomingMessageAsync(tenantId, conversationId, messageId, ct)
                        .ConfigureAwait(false);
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
