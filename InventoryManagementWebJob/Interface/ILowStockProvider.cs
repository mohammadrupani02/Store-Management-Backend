using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManagementWebJob.DTO;

namespace InventoryManagementWebJob.Interface
{
     public interface ILowStockProvider
    {
        Task<List<LowStockItemDto>> LowStockProvider();
    }
}
