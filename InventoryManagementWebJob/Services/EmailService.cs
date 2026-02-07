using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using InventoryManagementWebJob.DTO;
using InventoryManagementWebJob.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InventoryManagementWebJob.Services
{
    public class EmailService : IEmailProcessor
    {
        public readonly IConfiguration _config;
        public readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }
        public async Task ProcessEmail(LowStockItemDto store)
        {
            _logger.LogInformation($"Sending mail to {store.StoreName}");
            var smtpHost = _config["SmtpHost"];
            var smtpPort = int.Parse(_config["SmtpPort"]);
            var smtpEmail = _config["SmtpEmail"];
            var smtpPassword = _config["SmtpPassword"];

            var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpEmail, smtpPassword),
                EnableSsl = true
            };

            var bodyBuilder = new StringBuilder();
            bodyBuilder.AppendLine($"Low Stock alert for Store: {store.StoreName}");

            foreach (var product in store.LowStockProducts)
            {
                bodyBuilder.AppendLine($"Product: {product.ProductName} || Quantity: {product.Quantity}");
            }

            var mailMesssage = new MailMessage
            {
                From = new MailAddress(smtpEmail),
                Subject = "Low Stock Notification",
                Body = bodyBuilder.ToString(),
                IsBodyHtml = false
            };

            mailMesssage.To.Add(store.StoreEmail);

            try
            {
                await smtpClient.SendMailAsync(mailMesssage);
                _logger.LogInformation("Email sent to {Recipient}", store.StoreEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Recipient}", store.StoreEmail);
            }
        }
    }
}
