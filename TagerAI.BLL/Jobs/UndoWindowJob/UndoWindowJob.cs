using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.Common.Tenancy;

namespace TagerAI.BLL.Jobs.UndoWindowJob
{
    public class UndoWindowJob : IUndoWindowJob
    {
        private readonly ICurrentTenantAccessor _currentTenantAccessor;
        private readonly ILogger<UndoWindowJob> _logger;

        public UndoWindowJob(ICurrentTenantAccessor currentTenantAccessor, ILogger<UndoWindowJob> logger)
        {
            _currentTenantAccessor = currentTenantAccessor;
            _logger = logger;
        }

        [AutomaticRetry(Attempts = 8, DelaysInSeconds = new[] { 1, 2, 4, 8, 16, 30, 30, 30 })]
        public Task FinalizeIfNotUndoneAsync(Guid tenantId, Guid orderId, CancellationToken ct = default)
        {
            // TODO (US-6, stretch, cut-first): check Order.AutoSendStatus / Order.UndoDeadline,
            // finalize or revert the auto-sent order accordingly. No trigger fires this yet.
            using (_currentTenantAccessor.UseTenant(tenantId))
            {
                _logger.LogInformation(
                    "UndoWindowJob stub invoked: TenantId={TenantId}, OrderId={OrderId} — US-6 not yet scheduled.",
                    tenantId, orderId);
            }

            return Task.CompletedTask;
        }
    }
}