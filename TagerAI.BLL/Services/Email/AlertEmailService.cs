using System;
using System.Collections.Generic;
using System.Text;
using TagerAI.BLL.Services.Dashboard;

namespace TagerAI.BLL.Services.Email
{
    public class AlertEmailService : IAlertEmailService
    {
        private readonly IDashboardService _dashboardService;
        private readonly IEmailService _emailService;

        public AlertEmailService(
            IDashboardService dashboardService,
            IEmailService emailService)
        {
            _dashboardService = dashboardService;
            _emailService = emailService;
        }

        public async Task SendMorningAlertSnapshotAsync(
            Guid tenantId,
            string merchantEmail,
            string merchantName,
            string storeName)
        {
            var alertResult = await _dashboardService.GetAlertsAsync(tenantId);
            if (!alertResult.Success || alertResult.Data == null) return;

            var snapshot = alertResult.Data;

            // Only send if there are alerts
            if (snapshot.Alerts.Count == 0) return;

            var statsResult = await _dashboardService.GetSummaryAsync(tenantId);
            var stats = statsResult.Data?.Stats;

            var subject = $"☀️ Good morning, {merchantName} — {snapshot.TotalCount} things need attention today";

            var alertRows = string.Join("\n", snapshot.Alerts.Select(a =>
            {
                var dot = a.Severity == "high" ? "🔴"
                        : a.Severity == "medium" ? "🟡"
                        : "⚪";
                return $"<tr><td style='padding:10px 0;border-bottom:1px solid #f0f0f0'>{dot} {a.Message}</td></tr>";
            }));

            var statsHtml = stats == null ? "" : $"""
            <div style='margin:24px 0;display:flex;gap:16px;flex-wrap:wrap;'>
              <div style='background:#f8fafb;border-radius:12px;padding:16px 24px;flex:1;min-width:120px;'>
                <p style='margin:0;font-size:12px;color:#6b7280;'>Orders Today</p>
                <p style='margin:8px 0 0;font-size:24px;font-weight:700;color:#111827;'>{stats.OrdersToday}</p>
              </div>
              <div style='background:#f8fafb;border-radius:12px;padding:16px 24px;flex:1;min-width:120px;'>
                <p style='margin:0;font-size:12px;color:#6b7280;'>Revenue Today</p>
                <p style='margin:8px 0 0;font-size:24px;font-weight:700;color:#111827;'>EGP {stats.RevenueToday:N0}</p>
              </div>
              <div style='background:#f8fafb;border-radius:12px;padding:16px 24px;flex:1;min-width:120px;'>
                <p style='margin:0;font-size:12px;color:#6b7280;'>Unread Messages</p>
                <p style='margin:8px 0 0;font-size:24px;font-weight:700;color:#111827;'>{stats.UnreadMessages}</p>
              </div>
            </div>
            """;

            var html = $"""
            <!DOCTYPE html>
            <html>
            <body style='font-family:Inter,system-ui,sans-serif;background:#ffffff;margin:0;padding:0;'>
              <div style='max-width:560px;margin:0 auto;padding:40px 24px;'>

                <p style='font-size:13px;color:#0d9488;font-weight:600;letter-spacing:1px;text-transform:uppercase;margin:0;'>
                  TagerAI · {storeName}
                </p>

                <h1 style='font-size:28px;font-weight:700;color:#111827;margin:12px 0 0;line-height:1.3;'>
                  Good morning, {merchantName} ☀️
                </h1>

                <p style='font-size:15px;color:#6b7280;margin:12px 0 0;'>
                  Here is your daily snapshot for {DateTime.UtcNow:MMMM dd, yyyy}.
                </p>

                {statsHtml}

                <h2 style='font-size:16px;font-weight:600;color:#111827;margin:32px 0 12px;'>
                  Today's Alerts
                </h2>

                <table style='width:100%;border-collapse:collapse;'>
                  {alertRows}
                </table>

                <div style='margin:32px 0;text-align:center;'>
                  <a href='http://localhost:4200/dashboard'
                     style='display:inline-block;background:#0d9488;color:#ffffff;
                            font-weight:600;font-size:14px;padding:14px 32px;
                            border-radius:12px;text-decoration:none;'>
                    View Dashboard
                  </a>
                </div>

                <p style='font-size:12px;color:#9ca3af;text-align:center;margin:0;'>
                  TagerAI · Sent every morning at 8:00 AM
                </p>

              </div>
            </body>
            </html>
            """;

            await _emailService.SendDashboardAlertAsync(merchantEmail, subject, html);
        }
    }
}
