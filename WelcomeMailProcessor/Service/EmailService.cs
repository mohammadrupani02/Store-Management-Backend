using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WelcomeMailProcessor.DTO;
using WelcomeMailProcessor.Interface;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace WelcomeMailProcessor.Service
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;

        public EmailService(ILogger<EmailService> logger,IConfiguration configuration)
        {
            _logger = logger;            
            _configuration = configuration;
        }
        public async Task SendWelcomeEmailAsync(EmailPayload emailPayload)
        {
            var smtpHost = _configuration["SmtpHost"];
            var smtpPort = int.Parse(_configuration["SmtpPort"]);
            var smtpMail = _configuration["SmtpEmail"];
            var smtpPassword = _configuration["SmtpPassword"];

            var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpMail, smtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(smtpMail),
                Subject = "Welcome to Our App!",
                Body = $"<h2>Hello {emailPayload.StoreName}</h2><p>Thanks for registering with us.</p>",
                IsBodyHtml = true
            };

            mailMessage.To.Add(emailPayload.StoreEmail);

            try
            {
                _logger.LogInformation("Sending mail to {user}", emailPayload.StoreEmail);
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to send mail", ex);
                throw;
            }
        }
    }
}
