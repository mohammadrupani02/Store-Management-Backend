using System;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WelcomeMailProcessor.DTO;
using WelcomeMailProcessor.Interface;

namespace WelcomeMailProcessor
{
    public class WelcomeMailFunction
    {
        private readonly ILogger<WelcomeMailFunction> _logger;
        private readonly IEmailService _emailService;

        public WelcomeMailFunction(ILogger<WelcomeMailFunction> logger,IEmailService emailService)
        {
            _logger = logger;
            _emailService = emailService;
        }

        [Function("WelcomeMailFunction")]
        public async Task Run(
            [ServiceBusTrigger("welcome-email-queue", Connection = "ServiceBusConnection")]
            ServiceBusReceivedMessage message,
            ServiceBusMessageActions messageActions)
        {
            var messageBody = message.Body.ToString();
            _logger.LogInformation("Raw message body string: {body}", messageBody);
            _logger.LogInformation("Raw message body : {body}", message.Body);

            var payload = JsonSerializer.Deserialize<EmailPayload>(messageBody);

            _logger.LogInformation("Message ID: {id}", message.MessageId);
            _logger.LogInformation("Message Body: {body}", message.Body);
            _logger.LogInformation("Email: {email}", payload.StoreEmail);
            _logger.LogInformation("Username: {username}", payload.StoreName);
            _logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);

            await _emailService.SendWelcomeEmailAsync(payload);
            await messageActions.CompleteMessageAsync(message);
        }
    }
}
