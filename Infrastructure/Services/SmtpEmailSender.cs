using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");
            var host = smtpSettings["Host"];

            if (string.IsNullOrEmpty(host))
            {
                // Fallback to console mock logging in development/unconfigured environments
                Console.WriteLine($"[MOCK EMAIL] Sent to: {toEmail} | Subject: {subject}\nMessage: {htmlMessage}");
                return;
            }

            var port = int.Parse(smtpSettings["Port"] ?? "587");
            var username = smtpSettings["Username"];
            var password = smtpSettings["Password"];
            var fromAddress = smtpSettings["FromAddress"] ?? username;
            var displayName = smtpSettings["DisplayName"] ?? "İngiliz Kültür Dil Okulları";

            using (var client = new SmtpClient(host, port))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(username, password);
                client.EnableSsl = bool.Parse(smtpSettings["EnableSsl"] ?? "true");

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromAddress, displayName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}
