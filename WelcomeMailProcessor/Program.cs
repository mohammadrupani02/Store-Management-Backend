using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using WelcomeMailProcessor.Interface;
using WelcomeMailProcessor.Service;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Application Insights isn't enabled by default. See https://aka.ms/AAt8mw4.
//builder.Services
//    .AddApplicationInsightsTelemetryWorkerService()
//    .ConfigureFunctionsApplicationInsights();\

builder.Services
    .AddApplicationInsightsTelemetry()
    .AddScoped<IEmailService, EmailService>();

builder.Build().Run();
