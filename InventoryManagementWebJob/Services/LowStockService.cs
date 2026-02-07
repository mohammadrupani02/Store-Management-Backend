using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManagementWebJob.Data;
using InventoryManagementWebJob.DTO;
using InventoryManagementWebJob.Interface;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementWebJob.Services
{
    public class LowStockService : ILowStockProvider
    {
        public readonly AppDBContext _context;

        public LowStockService(AppDBContext context)
        {
            _context = context;
        }
        public async Task<List<LowStockItemDto>> LowStockProvider()
        {
            var storesWithLowStockProducts = await _context.Stores
                .Select(store => new LowStockItemDto
                {
                    StoreName = store.StoreName,
                    StoreEmail = store.StoreEmail,
                    LowStockProducts = store.Products
                        .Where(pr => pr.ProductQuantity < 10)
                        .Select(product => new LowStockProduct
                        {
                            ProductName = product.ProductName,
                            Quantity = product.ProductQuantity,
                            CategoryName = product.Category.CategoryName
                        }).ToList()
                })
                .ToListAsync();

            return storesWithLowStockProducts;
        }
    }
}
