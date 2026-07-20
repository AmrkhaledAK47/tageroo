using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Services.Email;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using TagerAI.BLL.Services.Dashboard;
namespace TagerAI.BLL.Jobs
{
    public class MorningAlertJob : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<MorningAlertJob> _logger;

        public MorningAlertJob(IServiceProvider services, ILogger<MorningAlertJob> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;

                // Calculate next 8:00 AM UTC
                var next8Am = new DateTime(now.Year, now.Month, now.Day, 8, 0, 0, DateTimeKind.Utc);
                if (now >= next8Am)
                    next8Am = next8Am.AddDays(1);

                var delay = next8Am - now;
                _logger.LogInformation("MorningAlertJob: next run in {Delay}", delay);

                await Task.Delay(delay, stoppingToken);

                if (stoppingToken.IsCancellationRequested) break;

                await SendAlertsToAllTenantsAsync(stoppingToken);
            }
        }

        private async Task SendAlertsToAllTenantsAsync(CancellationToken ct)
        {
            using var scope = _services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                
                var tenants = await context.TenantMemberships
                    .IgnoreQueryFilters()
                    .Include(m => m.Tenant)
                    .Include(m => m.User)
                    .Where(m => m.Role == "owner"
                             && m.Status == "active"
                             && m.Tenant.Status == "active"
                             && m.User.DeletedAt == null)
                    .ToListAsync(ct);

                _logger.LogInformation("MorningAlertJob: found {Count} active tenant owners", tenants.Count);

                foreach (var membership in tenants)
                {
                    
                    using var tenantScope = _services.CreateScope();
                    var alertEmailService = tenantScope.ServiceProvider
                        .GetRequiredService<IAlertEmailService>();
                    var currentTenantAccessor = tenantScope.ServiceProvider
                        .GetRequiredService<ICurrentTenantAccessor>();

                    try
                    {
                       
                        using (currentTenantAccessor.UseTenant(
                            membership.TenantId, membership.UserId, membership.Role))
                        {
                            await alertEmailService.SendMorningAlertSnapshotAsync(
                                tenantId: membership.TenantId,
                                merchantEmail: membership.User.Email!,
                                merchantName: membership.User.Name,
                                storeName: membership.Tenant.StoreName);
                        }

                        _logger.LogInformation(
                            "Morning alert sent to {Email} for tenant {TenantId}",
                            membership.User.Email, membership.TenantId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Failed to send morning alert to {Email}",
                            membership.User.Email);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MorningAlertJob failed");
            }
        }
    }
}