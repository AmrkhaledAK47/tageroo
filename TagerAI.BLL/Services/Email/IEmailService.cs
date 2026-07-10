using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);

<<<<<<< HEAD
        Task SendEmailForInvitationAsync(string toEmail, string Token);
=======

        Task SendEmailForInvitationAsync(string toEmail, string Token);

>>>>>>> f9a1543c81898359da3f30e638ecd48a7d91ec09
        Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken,string userId);

    }
}
