namespace InventoryManagementSystem.Models.DTOS
{
    public class ProductByCategoryDTO
    {
        public string CategoryName { get; set; }
        public List<ProductInfoDTO> Products { get; set; }
    }
}
