using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem.Models.Entities
{
    public class Store
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string StoreEmail { get; set; }
        public string StorePassword { get; set; }
        public List<Product> Products { get; set; }
        public List<StoreCustomer> StoreCustomers { get; set; }
        public List<Order> Orders { get; set; }
    }
}
