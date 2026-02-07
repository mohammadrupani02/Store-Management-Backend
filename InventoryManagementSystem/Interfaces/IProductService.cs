using InventoryManagementSystem.Models.DTOS;

namespace InventoryManagementSystem.Interfaces
{
    public interface IProductService
    {
        Task<ResponseProductDTO> CreateProductAsync(AddToStoreDTO addToStoreDTO, int storeId);
        Task<List<string>> GetCategory(int storeId);
        Task<InventoryResponseDTO> GetInventoryAsync(int storeId);
        Task<ProductByCategoryDTO> GetProductByCategoryAsync(int storeId, string categoryName);
        Task<ProductInfoDTO> GetProductByProductNameAsync(int storeId, string productName);
        Task<string> UpdateProductInStoreAsync(UpdateProductDTO updateProductDTO, int storeId);
        Task<string> DeleteProductFromStoreAsync(int storeId, int productId);
        Task<string> ConvertImageToBase64Async(IFormFile? image);
        Task<string> UploadImageAsync(IFormFile? image);
    }
}
