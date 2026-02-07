namespace InventoryManagementSystem.Models.DTOS
{
    public class OrderHistoryDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; }
        public List<ItemDTO> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class ItemDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class OrderHistoryResponseDTO
    {
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public List<OrderHistoryDTO> OrderHistory { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
