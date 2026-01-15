using System.Net;
using System.Net.Mail;

namespace CouplesNexus.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var mailSection = _config.GetSection("EmailSettings");

            var host = mailSection["MailServer"];
            var port = int.Parse(mailSection["MailPort"]);
            var fromEmail = mailSection["SenderEmail"];
            var password = mailSection["Password"];
            var senderName = mailSection["SenderName"];

            var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(fromEmail, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, senderName),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
        }
    }
}