using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Orchestrators;
using TagerAI.Common.Tenancy;

namespace TagerAI.BLL.Jobs.AiInsightsJob
{
    public class AiInsightsJob : IAiInsightsJob
    {
        private readonly IAiInsightsOrchestrator _aiInsightsOrchestrator;
        private readonly ICurrentTenantAccessor _currentTenantAccessor;
        private readonly ILogger<AiInsightsJob> _logger;

        public AiInsightsJob(
            IAiInsightsOrchestrator aiInsightsOrchestrator,
            ICurrentTenantAccessor currentTenantAccessor,
            ILogger<AiInsightsJob> logger)
        {
            _aiInsightsOrchestrator = aiInsightsOrchestrator;
            _currentTenantAccessor = currentTenantAccessor;
            _logger = logger;
        }
        [Queue("medium")]
        [AutomaticRetry(Attempts = 8, DelaysInSeconds = new[] { 1, 2, 4, 8, 16, 30, 30, 30 })]
        public async Task ProcessAsync(Guid tenantId, Guid customerId, CancellationToken ct = default)
        {
            _logger.LogInformation(
                "AiInsightsJob dequeued: TenantId={TenantId}, CustomerId={CustomerId}", tenantId, customerId);

            // Same tenant-context fix we learned from AI-SYS-05: Hangfire runs in a fresh DI scope,
            // so ICurrentTenantAccessor must be set explicitly before hitting any tenant-scoped repository.
            using (_currentTenantAccessor.UseTenant(tenantId))
            {
                await JobTimeoutGuard.RunWithTimeoutAsync(
                    innerCt => _aiInsightsOrchestrator.RunForCustomerAsync(tenantId, customerId, innerCt),
                    ct, _logger, nameof(AiInsightsJob));
            }
        }
    }
    }
