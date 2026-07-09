using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace TagerAI.BLL.Services.Email
{
    public class EmailService : IEmailService
    {


        public Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken)
        {
            // TODO: plug in real email provider (SendGrid, SMTP, etc.)
            // For now just return completed so the flow works
            Console.WriteLine($"[EmailService] Password reset for {toEmail}, token: {resetToken}");
            return Task.CompletedTask;
        }
        public Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken)
        {
            Console.WriteLine($"[DEV EMAIL] Email Confirmation | To: {toEmail} | Token: {confirmationToken}");
            return Task.CompletedTask;
        }


        // This Code Written For Email Inviation BY (Youssef)
        public async Task SendEmailForInvitationAsync(string toEmail, string Token)
        {
            // for dev only
            Console.WriteLine($"https://localhost:7037/api/Invitation/accept?Token={Token}");
             await Task.CompletedTask;
        }

        //private readonly IConfiguration _configuration;

        //public EmailService(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //}
        //public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken)
        //{
        //    var encodedToken = WebUtility.UrlEncode(resetToken);
        //    var encodedEmail = WebUtility.UrlEncode(toEmail);

        //    var frontendBaseUrl = _configuration["AppSettings:FrontendBaseUrl"] ?? "http://localhost:3000";
        //    var resetLink = $"{frontendBaseUrl}/reset-password?token={encodedToken}&email={encodedEmail}";

        //    var subject = "Reset Your TagerAI Password";

        //    var body = $"""
        //    <html>
        //    <body style="font-family: Arial, sans-serif; padding: 20px;">
        //        <h2>Password Reset Request</h2>
        //        <p>Hello {userName},</p>
        //        <p>We received a request to reset your password. Click the button below to set a new password.</p>
        //        <p>
        //            <a href="{resetLink}"
        //               style="background-color:#4F46E5;color:white;padding:12px 24px;
        //                      text-decoration:none;border-radius:6px;display:inline-block;">
        //                Reset Password
        //            </a>
        //        </p>
        //        <p>This link expires in <strong>1 hour</strong>.</p>
        //        <p>If you did not request a password reset, you can safely ignore this email.</p>
        //        <p>— The TagerAI Team</p>
        //    </body>
        //    </html>
        //    """;

        //    await SendAsync(toEmail, subject, body);
        //}

        //public async Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationToken)
        //{
        //    var encodedToken = WebUtility.UrlEncode(confirmationToken);
        //    var encodedEmail = WebUtility.UrlEncode(toEmail);

        //    // This hits your backend confirm-email endpoint directly
        //    var apiBaseUrl = _configuration["AppSettings:ApiBaseUrl"] ?? "http://localhost:5000";
        //    var confirmationLink = $"{apiBaseUrl}/api/auth/confirm-email?token={encodedToken}&email={encodedEmail}";

        //    var subject = "Confirm Your TagerAI Account";

        //    var body = $"""
        //    <html>
        //    <body style="font-family: Arial, sans-serif; padding: 20px;">
        //        <h2>Welcome to TagerAI, {userName}!</h2>
        //        <p>Thank you for registering. Please confirm your email address to activate your account.</p>
        //        <p>
        //            <a href="{confirmationLink}"
        //               style="background-color:#4F46E5;color:white;padding:12px 24px;
        //                      text-decoration:none;border-radius:6px;display:inline-block;">
        //                Confirm Email
        //            </a>
        //        </p>
        //        <p>This link expires in <strong>24 hours</strong>.</p>
        //        <p>If you did not create a TagerAI account, you can safely ignore this email.</p>
        //        <p>— The TagerAI Team</p>
        //    </body>
        //    </html>
        //    """;

        //    await SendAsync(toEmail, subject, body);
        //}

        //private async Task SendAsync(string toEmail, string subject, string htmlBody)
        //{
        //    var smtpHost = _configuration["EmailSettings:SmtpHost"]
        //        ?? throw new InvalidOperationException("EmailSettings:SmtpHost not configured");

        //    var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "1025");
        //    var fromAddress = _configuration["EmailSettings:FromAddress"]
        //        ?? throw new InvalidOperationException("EmailSettings:FromAddress not configured");

        //    using var client = new SmtpClient(smtpHost, smtpPort);

        //    // For production add these to appsettings:
        //    // EmailSettings:SmtpUsername and EmailSettings:SmtpPassword
        //    var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
        //    var smtpPassword = _configuration["EmailSettings:SmtpPassword"];

        //    if (!string.IsNullOrEmpty(smtpUsername) && !string.IsNullOrEmpty(smtpPassword))
        //    {
        //        client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
        //        client.EnableSsl = true;
        //    }

        //    using var message = new MailMessage
        //    {
        //        From = new MailAddress(fromAddress, "TagerAI"),
        //        Subject = subject,
        //        Body = htmlBody,
        //        IsBodyHtml = true
        //    };

        //    message.To.Add(toEmail);

        //    await client.SendMailAsync(message);
        //}
    }
}
