using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Jobs.AiMemoryJob;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace TagerAI.BLL.Jobs.AIMemorySweepJob
{

    // Runs once a day (registered as a Hangfire RecurringJob in Program.cs).
    // Finds conversations with activity in the last 24h across all tenants and
    // enqueues a per-conversation AiMemoryJob for each — same tenant-iteration
    // pattern as NotificationSweepService, but Hangfire-driven instead of PeriodicTimer.
    [Queue("low")]
    public class AiMemoryDailySweepJob : IAiMemoryDailySweepJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentTenantAccessor _currentTenantAccessor;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly ILogger<AiMemoryDailySweepJob> _logger;

        public AiMemoryDailySweepJob(
            IUnitOfWork unitOfWork,
            ICurrentTenantAccessor currentTenantAccessor,
            IBackgroundJobClient backgroundJobClient,
            ILogger<AiMemoryDailySweepJob> logger)
        {
            _unitOfWork = unitOfWork;
            _currentTenantAccessor = currentTenantAccessor;
            _backgroundJobClient = backgroundJobClient;
            _logger = logger;
        }

        public async Task RunAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("AiMemoryDailySweepJob started at {Time}", DateTimeOffset.UtcNow);

            // Need cross-tenant read here — suppress the tenant filter to list all active tenants first.
            List<Guid> tenantIds;
            using (_currentTenantAccessor.SuppressTenantFilter())
            {
                tenantIds = await _unitOfWork.Tenants.GetQueryable()
                    .Select(t => t.Id)
                    .ToListAsync(ct);
            }

            var since = DateTimeOffset.UtcNow.AddDays(-1);

            foreach (var tenantId in tenantIds)
            {
                using (_currentTenantAccessor.UseTenant(tenantId))
                {
                    var activeConversationIds = await _unitOfWork.Conversations
                    .GetActiveConversationIdsSinceAsync(tenantId, since, ct);

                    foreach (var conversationId in activeConversationIds)
                    {
                        _backgroundJobClient.Enqueue<IAiMemoryJob>(job =>
                            job.ProcessAsync(tenantId, conversationId, CancellationToken.None));
                    }

                    _logger.LogInformation(
                        "AiMemoryDailySweepJob: tenant {TenantId} — enqueued {Count} conversation summaries",
                        tenantId, activeConversationIds.Count);
                }
            }
        }
    }
}