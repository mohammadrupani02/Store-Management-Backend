using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace InventoryManagementWebJob.DTO
{
    public class LowStockProduct
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string CategoryName { get; set; }
    }
    public class LowStockItemDto
    {
         public string StoreName { get; set; }
         public string StoreEmail { get; set; }
         public List<LowStockProduct> LowStockProducts { get; set; }
    }
}
