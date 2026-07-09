using System;
using System.Collections.Generic;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);

<<<<<<< HEAD
        Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken);
        Task SendEmailForInvitationAsync(string toEmail, string Token);
=======
        Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken,string userId);
>>>>>>> e1d584d3601d9a635e935315e5f92b443986ffaf

    }
}
