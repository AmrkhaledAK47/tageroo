using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);

        Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken);
        Task SendEmailForInvitationAsync(string toEmail, string Token);

    }
}
