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
                    _settings.Password!);
            }

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }

<<<<<<< HEAD

        // This Code Written For Email Inviation BY (Youssef)
        public async Task SendEmailForInvitationAsync(string toEmail, string Token)
        {
            // for dev only
            Console.WriteLine($"https://localhost:7037/api/Invitation/accept?Token={Token}");
             await Task.CompletedTask;
        }

        //private readonly IConfiguration _configuration;
=======
        public async Task SendEmailConfirmationAsync(
       string toEmail,
       string userName,
       string confirmationToken,
       string userId)
        {
            // CHANGED: userId in URL instead of email
            var link = $"http://localhost:4200/auth/confirm-email" +
                       $"?userId={Uri.EscapeDataString(userId)}" +
                       $"&token={Uri.EscapeDataString(confirmationToken)}";
>>>>>>> e1d584d3601d9a635e935315e5f92b443986ffaf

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
            await smtp.ConnectAsync(_settings.Host, _settings.Port, false);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
                await smtp.AuthenticateAsync(_settings.Username, _settings.Password!);

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
    }
