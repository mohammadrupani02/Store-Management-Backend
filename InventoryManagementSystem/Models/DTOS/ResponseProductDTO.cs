namespace InventoryManagementSystem.Models.DTOS
{
    public class ResponseProductDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public ProductDTO Product { get; set; }
    }

    public class ProductDTO
    {
        public int ProductId {  get; set; }
        public string StoreName { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPerUnitCostPrice { get; set; }
        public decimal ProductPerUnitSellPrice { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
    }
}
