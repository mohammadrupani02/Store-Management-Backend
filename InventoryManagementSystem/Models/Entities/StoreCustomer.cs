using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models.Entities
{
    public class StoreCustomer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StoreCustomerId { get; set; }
        public int StoreID { get; set; }
        public Store Store { get; set; }
        public int CustomerID { get; set; }
        public Customer Customer { get; set; }
        public int LoyaltyCount { get; set; }
    }
}
