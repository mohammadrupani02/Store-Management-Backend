namespace InventoryManagementSystem.Models.DTOS
{
    public class InventoryResponseDTO
    {
        public string StoreName { get; set; }
        public List<CategoryGroupDTO> Categories { get; set; }
    }

    public class CategoryGroupDTO
    {
        public string Category { get; set; }
        public List<ProductInfoDTO> Products { get; set; }
    }
}
