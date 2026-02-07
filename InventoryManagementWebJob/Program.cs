using System;
using System.IO;
using System.Threading.Tasks;
using InventoryManagementWebJob;
using InventoryManagementWebJob.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.WebJobs;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Windows.Markup;
using InventoryManagementWebJob.Interface;
using InventoryManagementWebJob.Services;

class Program
{
    static async Task Main(string[] args)
    {
        var host = new HostBuilder()
            .ConfigureAppConfiguration(config =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory())
                      .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureWebJobs(config =>
            {
                config.AddTimers();
            })
            .ConfigureServices((context, services) =>
            {
                services.AddDbContext<AppDBContext>(options =>
                    options.UseSqlServer(context.Configuration.GetConnectionString("DefaultConnection")));
                services.AddScoped<ILowStockProvider,LowStockService>();
                services.AddScoped<IEmailProcessor, EmailService>();
                services.AddTransient<LowStockMailFunction>();
                services.AddApplicationInsightsTelemetryWorkerService();
            })
            .ConfigureLogging(logging =>
            {
                logging.AddConsole();
            })
            .Build();

        
        var job = host.Services.GetRequiredService<LowStockMailFunction>();
        await job.Run();
    }
}
