using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Services.Notifications;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace TagerAI.BLL.Jobs
{
    public class NotificationSweepService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationSweepService> _logger;

        public NotificationSweepService(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationSweepService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Notification Sweep Service Started");
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(3));

            do
            {
                _logger.LogInformation("Running notification sweep at {Time}", DateTime.UtcNow);
                try
                {
                    await RunSweepAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification sweep failed");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task RunSweepAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Scanning tenants...");
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

           
            var rawConnStr = db.Database.GetConnectionString();
            var maskedConnStr = System.Text.RegularExpressions.Regex.Replace(
                rawConnStr ?? "(null)",
                @"(Password|Pwd)=[^;]*",
                "$1=****",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            _logger.LogInformation("AppDbContext connection string: {ConnStr}", maskedConnStr);

            var rawSqlCount = await db.Database
                .SqlQueryRaw<int>("SELECT COUNT(*)::int AS \"Value\" FROM tenant_memberships")
                .FirstAsync(stoppingToken);
            _logger.LogInformation("Raw SQL COUNT(*) on tenant_memberships: {Count}", rawSqlCount);

            var totalMemberships = await db.TenantMemberships
                .IgnoreQueryFilters()
                .CountAsync(stoppingToken);
            var distinctStatuses = await db.TenantMemberships
                .IgnoreQueryFilters()
                .Select(m => m.Status)
                .Distinct()
                .ToListAsync(stoppingToken);

            _logger.LogInformation(
                "TenantMemberships total rows: {Total}. Distinct Status values found: [{Statuses}]",
                totalMemberships,
                string.Join(", ", distinctStatuses.Select(s => $"'{s}'")));

            var pairs = await db.TenantMemberships
                .IgnoreQueryFilters()
                .Where(m => m.Status == "active")
                .Select(m => new { m.TenantId, m.UserId, m.Role })
                .Distinct()
                .ToListAsync(stoppingToken);
            _logger.LogInformation("Found {Count} active tenant memberships", pairs.Count);

            foreach (var pair in pairs)
            {
                _logger.LogInformation(
                "Checking tenant {TenantId} user {UserId}",
                pair.TenantId,
                pair.UserId);
                if (stoppingToken.IsCancellationRequested) break;

               
                using var pairScope = _scopeFactory.CreateScope();
                var notificationService = pairScope.ServiceProvider
                    .GetRequiredService<INotificationService>();

                
                var currentTenantAccessor = pairScope.ServiceProvider
                    .GetRequiredService<ICurrentTenantAccessor>();

                try
                {
                    using (currentTenantAccessor.UseTenant(pair.TenantId, pair.UserId, pair.Role))
                    {
                        await notificationService.RunThresholdChecksAsync(pair.TenantId, pair.UserId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Threshold check failed for tenant {TenantId} user {UserId}",
                        pair.TenantId, pair.UserId);
                }
            }
        }
    }
}