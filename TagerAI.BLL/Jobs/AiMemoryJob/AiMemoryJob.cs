using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Orchestrators;
using TagerAI.Common.Tenancy;

namespace TagerAI.BLL.Jobs.AiMemoryJob
{
    public class AiMemoryJob : IAiMemoryJob
    {
        private readonly IAiMemoryOrchestrator _aiMemoryOrchestrator;
        private readonly ICurrentTenantAccessor _currentTenantAccessor;
        private readonly ILogger<AiMemoryJob> _logger;

        public AiMemoryJob(
            IAiMemoryOrchestrator aiMemoryOrchestrator,
            ICurrentTenantAccessor currentTenantAccessor,
            ILogger<AiMemoryJob> logger)
        {
            _aiMemoryOrchestrator = aiMemoryOrchestrator;
            _currentTenantAccessor = currentTenantAccessor;
            _logger = logger;
        }
        [Queue("low")]
        [AutomaticRetry(Attempts = 8, DelaysInSeconds = new[] { 1, 2, 4, 8, 16, 30, 30, 30 })]
        public async Task ProcessAsync(Guid tenantId, Guid conversationId, CancellationToken ct = default)
        {
            _logger.LogInformation(
                "AiMemoryJob dequeued: TenantId={TenantId}, ConversationId={ConversationId}", tenantId, conversationId);

            using (_currentTenantAccessor.UseTenant(tenantId))
            {
                await JobTimeoutGuard.RunWithTimeoutAsync(
                    innerCt => _aiMemoryOrchestrator.SummarizeConversationAsync(tenantId, conversationId, innerCt),
                    ct, _logger, nameof(AiMemoryJob));
            }
        }
    }
}