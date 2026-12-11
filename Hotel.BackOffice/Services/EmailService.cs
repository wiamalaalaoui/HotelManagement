using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace Hotel.BackOffice.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService()
        {
            _configuration = new ConfigurationBuilder()
                .AddUserSecrets<EmailService>(optional: true)
                .AddEnvironmentVariables()
                .Build();
        }

        public async Task EnvoyerEmailAsync(
            string destinataire,
            string sujet,
            string contenuHtml,
            byte[]? fichierPdf = null,
            string nomFichier = "Reservation.pdf")
        {
            var settings =
                _configuration.GetSection("EmailSettings");

            string smtpServer =
                settings["SmtpServer"] ?? "smtp.gmail.com";

            int port = int.Parse(
                settings["Port"] ?? "587");

            string senderName =
                settings["SenderName"] ?? "Hotel Management";

            string senderEmail =
                settings["SenderEmail"] ?? "";

            string username =
                settings["Username"] ?? "";

            string password =
                settings["Password"] ?? "";

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "La configuration SMTP est incomplète.");
            }

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    senderName,
                    senderEmail));

            message.To.Add(
                MailboxAddress.Parse(destinataire));

            message.Subject = sujet;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = contenuHtml
            };

            if (fichierPdf != null)
            {
                bodyBuilder.Attachments.Add(
                    nomFichier,
                    fichierPdf,
                    ContentType.Parse("application/pdf"));
            }

            message.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            smtp.Timeout = 30000;

            await smtp.ConnectAsync(
                smtpServer,
                port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                username,
                password);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}