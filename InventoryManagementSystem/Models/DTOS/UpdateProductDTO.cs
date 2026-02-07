using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.DTOS
{
    public class UpdateProductDTO
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Product name must contain between 3 to 30 characters")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Cost price is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal ProductPerUnitCostPrice { get; set; }

        [Required(ErrorMessage = "Sell price is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal ProductPerUnitSellPrice { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Product quantity must be greater than zero.")]
        public int ProductQuantity { get; set; }
    }
}
