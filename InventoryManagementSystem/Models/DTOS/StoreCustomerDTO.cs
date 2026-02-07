using InventoryManagementSystem.Models.Entities;

namespace InventoryManagementSystem.Models.DTOS
{
    public class CustDTO
    {
        public string CustomerName { get; set; }
        public string CustomerContactNumber { get; set; }
        public decimal Revenue { get; set; }
        public int LoyaltyCount { get; set; }
    }
    public class StoreCustomerDTO
    {
        public string StoreName { get; set; }
        public List<CustDTO> Customers { get; set; }
    }

    
}
