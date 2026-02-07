namespace InventoryManagementSystem.Models.DTOS
{
    public class ProductInfoDTO
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPerUnitCostPrice { get; set; }
        public decimal ProductPerUnitSellPrice { get; set; }
        public int ProductQuantity { get; set; }
    }
}
