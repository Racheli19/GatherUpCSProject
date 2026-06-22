using System;
using MailKit.Net.Smtp;
using MimeKit;
using GatherUp.core.Interfaces;

namespace GatherUp.Infrastructure.Email
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail;
        private readonly string _appPassword;

        public EmailService(string senderEmail, string appPassword)
        {
            _senderEmail = senderEmail;
            _appPassword = appPassword;
        }


        public void SendEmail(string to, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("GatherUp System", _senderEmail));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;

                message.Body = new TextPart("plain")
                {
                    Text = body
                };

                using (var client = new SmtpClient())
                {
                    client.Connect(_smtpServer, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                    client.Authenticate(_senderEmail, _appPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }

                Console.WriteLine($"[Email Service] Real email sent successfully to {to}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Email Error] Failed to send real email: {ex.Message}");
            }
        }
    }
}