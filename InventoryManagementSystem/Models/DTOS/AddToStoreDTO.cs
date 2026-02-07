using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.DTOS
{
    public class AddToStoreDTO
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Category name must contain between 3 to 30 characters")]
        public string CategoryName { get; set; }
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Product name must contain between 3 to 30 characters")]
        public string ProductName { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Product cost price must be greater than zero.")]
        public decimal ProductPerUnitCostPrice { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Product MRP must be greater than zero.")]
        public decimal ProductPerUnitSellPrice { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Product quantity must be greater than zero.")]
        public int ProductQuantity { get; set; }
        public IFormFile Image { get; set; }
    }
}
