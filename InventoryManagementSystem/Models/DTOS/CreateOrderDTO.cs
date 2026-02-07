using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace InventoryManagementSystem.Models.DTOS
{
    public class CustomerDTO
    {
        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(25,MinimumLength = 3,ErrorMessage = "Customer name must contain between 3 to 25 characters")]
        public string CustomerName { get; set; }
        [StringLength(10,MinimumLength =10,ErrorMessage ="Must be of 10 digits")]
        public string CustomerContactNumber { get; set; }
    }

    public class OrderItemDTO
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Product quantity must be greater than zero.")]
        public int Quantity { get; set; }
    }

    public class CreateOrderDTO
    {  
        public CustomerDTO CustomerDTO { get; set; }
        public List<OrderItemDTO> OrderItemDTOs { get; set; }
    }
}
