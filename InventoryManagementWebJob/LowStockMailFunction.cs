using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using InventoryManagementWebJob.Interface;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;

namespace InventoryManagementWebJob
{
    public class LowStockMailFunction
    {
        private readonly ILowStockProvider _lowStockProvider;
        private readonly IEmailProcessor _emailProcessor;
        private readonly ILogger<LowStockMailFunction> _logger;

        public LowStockMailFunction(ILogger<LowStockMailFunction> logger, ILowStockProvider lowStockProvider,IEmailProcessor emailProcessor)
        {
            _lowStockProvider = lowStockProvider;
            _emailProcessor = emailProcessor;
            _logger = logger;
        }

        [FunctionName("LowStockTimeTrigger")]
        public async Task Run()
        {
            _logger.LogInformation("Execution of webjob started");
            var lowStockStore = await _lowStockProvider.LowStockProvider();

            if (!lowStockStore.Any())
            {
                _logger.LogWarning("All the store have sufficient inventory");
                return;
            }

            foreach (var store in lowStockStore) 
            {
                await _emailProcessor.ProcessEmail(store);
            }
        }
    }
}
