using System.Diagnostics.Contracts;

namespace InventoryManagementSystem.Models.DTOS
{
    public class ResponseItemDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
    public class ResponseOrderDTO
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public DateOnly OrderDate { get; set; }
        public List<ResponseItemDTO> OrderItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
