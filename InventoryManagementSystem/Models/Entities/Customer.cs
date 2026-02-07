using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.Entities
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContactNumber { get; set; }
        public List<Order> Orders { get; set; }
        //public int StoreId { get; set; }
        //public Store Store { get; set; }
        public List<StoreCustomer> StoreCustomers { get; set; }
        //public int LoyaltyCount { get; set; } 
    }
}
