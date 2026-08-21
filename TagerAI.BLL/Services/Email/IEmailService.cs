using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);

        Task SendEmailForInvitationAsync(string toEmail, string Token);

        Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken, string userId);
        Task SendDashboardAlertAsync(string toEmail, string subject, string htmlBody);
        Task SendEmailForTrackingOrdernAsync(string toEmail, Guid trackorderId);

    }
}
