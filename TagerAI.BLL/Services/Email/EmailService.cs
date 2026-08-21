using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;

using System.Text;
using TagerAI.BLL.Infrastructure.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace TagerAI.BLL.Services.Email
{
    public class EmailService : IEmailService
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
                $"{_settings.FrontendBaseUrl.TrimEnd('/')}/auth/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(resetToken)}";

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

            await smtp.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTlsWhenAvailable);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password!);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }


        // This Code Written For Email Inviation BY (Youssef)
        public async Task SendEmailForInvitationAsync(string toEmail, string Token)
        {
            var link =
                $"{_settings.FrontendBaseUrl.TrimEnd('/')}/auth/Put-password-Invitation?Token={Token}";

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("TagerAI", _settings.From));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Put your password";

            message.Body = new TextPart("html")
            {
                Text = $"""
                <h2>Hello</h2>

                <p>If want to join us </p>

                <p>
                    <a href="{link}">
                        Accept Invite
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
                    _settings.Password!);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);


        }

        //private readonly IConfiguration _configuration;
        public async Task SendEmailConfirmationAsync(
       string toEmail,
       string userName,
       string confirmationToken,
       string userId)
        {
            // CHANGED: userId in URL instead of email
            var link = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/auth/confirm-email" +
                       $"?userId={Uri.EscapeDataString(userId)}" +
                       $"&token={Uri.EscapeDataString(confirmationToken)}";

            var message = BuildMessage(
                toEmail: toEmail,
                subject: "Confirm your TagerAI account",
                htmlBody: $"""
                <h2>Welcome {userName}!</h2>
                <p>Thank you for registering.</p>
                <p>Please confirm your email address by clicking below:</p>
                <p>
                    <a href="{link}"
                       style="background:#4F46E5;color:white;padding:12px 24px;
                              text-decoration:none;border-radius:6px;display:inline-block;">
                        Confirm Email
                    </a>
                </p>
                <p>If you did not create a TagerAI account, ignore this email.</p>
                """
            );

            await SendAsync(message);
        }

        private MimeMessage BuildMessage(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("TagerAI", _settings.From));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlBody };
            return message;
        }

        private async Task SendAsync(MimeMessage message)
        {
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTlsWhenAvailable);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
                await smtp.AuthenticateAsync(_settings.Username, _settings.Password!);

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }



        public async Task SendDashboardAlertAsync(string toEmail, string subject, string htmlBody)
        {

            var message = BuildMessage(
                toEmail: toEmail,
                subject: subject,
                htmlBody: htmlBody
            );

            await SendAsync(message);
        }


        public async Task SendEmailForTrackingOrdernAsync(string toEmail, Guid orderId)
        {
            var link =
                $"{_settings.FrontendBaseUrl.TrimEnd('/')}/TrackOrder/{orderId}";

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("TagerAI", _settings.From));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Put your password";

            message.Body = new TextPart("html")
            {
                Text = $"""
                <h2>TagerAI</h2>

                <p> Track your order from this link : {link}  </p>
                  
                """
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_settings.Host, _settings.Port, false);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password!);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);


        }

    }
}