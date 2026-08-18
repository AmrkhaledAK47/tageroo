using Hangfire;
using Hangfire.Storage.Monitoring;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TagerAI.BLL.Services.Email;
using TagerAI.Common.Constants;
using TagerAI.DAL.Data.Models;

namespace TagerAI.BLL.Jobs;

// SYS-18 AC: "Alert admin when dead-letter queue has more than 10 items".
// Hangfire doesn't have a literal separate dead-letter queue — a job that exhausts all
// its AutomaticRetry attempts moves to the "Failed" state, which is the functional
// equivalent here. This job runs periodically and checks that count.
public class HangfireHealthMonitorJob : IHangfireHealthMonitorJob
{
    private const int DeadLetterThreshold = 10;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<HangfireHealthMonitorJob> _logger;

    public HangfireHealthMonitorJob(
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<HangfireHealthMonitorJob> logger)
    {
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
    }

    [Queue("low")]
    public async Task CheckDeadLetterThresholdAsync(CancellationToken ct = default)
    {
        var monitoringApi = JobStorage.Current.GetMonitoringApi();
        var failedCount = monitoringApi.FailedCount();

        _logger.LogInformation("HangfireHealthMonitorJob: current Failed job count = {FailedCount}", failedCount);

        if (failedCount <= DeadLetterThreshold)
        {
            return;
        }

        var admins = await _userManager.GetUsersInRoleAsync(PlatformRoles.Admin);

        if (admins.Count == 0)
        {
            _logger.LogWarning(
                "HangfireHealthMonitorJob: Failed count {FailedCount} exceeds threshold {Threshold}, but no Admin users found to alert.",
                failedCount, DeadLetterThreshold);
            return;
        }

        var subject = $"TagerAI Alert: {failedCount} failed background jobs";
        var htmlBody = $"""
            <p>The Hangfire "Failed" job count has exceeded the alert threshold of {DeadLetterThreshold}.</p>
            <p>Current failed count: <strong>{failedCount}</strong></p>
            <p>Please review the Hangfire dashboard at <code>/hangfire</code> (Failed Jobs tab).</p>
            """;

        foreach (var admin in admins)
        {
            if (string.IsNullOrWhiteSpace(admin.Email))
            {
                continue;
            }

            try
            {
                await _emailService.SendDashboardAlertAsync(admin.Email, subject, htmlBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HangfireHealthMonitorJob: failed to send dead-letter alert email to {Email}", admin.Email);
            }
        }
    }
}