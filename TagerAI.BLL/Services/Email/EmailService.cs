using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;

using System.Text;
using TagerAI.BLL.Infrastructure.Email;
using MailKit.Net.Smtp;
using MimeKit;

namespace TagerAI.BLL.Services.Email
{
    public class EmailService:IEmailService
    {

        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }
        public async Task SendPasswordResetEmailAsync(
        string toEmail,
        string userName,
        string resetToken)
        {
            var link =
                $"http://localhost:4200/auth/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(resetToken)}";

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("TagerAI", _settings.From));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Reset your password";

            message.Body = new TextPart("html")
            {
                Text = $"""
                <h2>Hello {userName},</h2>

                <p>You requested to reset your password.</p>

                <p>
                    <a href="{link}">
                        Reset Password
                    </a>
                </p>

                <p>If you didn't request this, ignore this email.</p>
                """
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_settings.Host, _settings.Port, false);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }

        public async Task SendEmailConfirmationAsync(
            string toEmail,
            string userName,
            string confirmationToken)
        {
            var link =
                $"http://localhost:4200/auth/confirm-email?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(confirmationToken)}";

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("TagerAI", _settings.From));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Confirm your email";

            message.Body = new TextPart("html")
            {
                Text = $"""
                <h2>Welcome {userName}!</h2>

                <p>Thank you for registering.</p>

                <p>Please confirm your email address by clicking below:</p>

                <p>
                    <a href="{link}">
                        Confirm Email
                    </a>
                </p>
                """
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_settings.Host, _settings.Port, false);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}
