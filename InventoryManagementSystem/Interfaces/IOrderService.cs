using InventoryManagementSystem.Models.DTOS;

namespace InventoryManagementSystem.Interfaces
{
    public interface IOrderService
    {
        Task<ResponseOrderDTO> CreateOrderAsync(int storeId,CreateOrderDTO createOrderDTO);
        Task<OrderHistoryResponseDTO> GetOrderHistoryAsync(int storeId, string customerContactNumber);
    }
}
