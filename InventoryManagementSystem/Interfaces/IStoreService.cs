using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem.Interfaces
{
    public interface IStoreService
    {
        Task<ResponseStoreDTO> CreateStoreAsync(RegisterStoreDTO registerStoreDTO);
        Task<LoginResponseStoreDTO> LoginStoreAsync(LoginStoreDTO loginStoreDTO);
        Task<string> UpdateStoreAsync(int storeId, UpdateStoreDTO updateStoreDTO);
        Task<StoreCustomerDTO> GetAllCustomersAsync(int storeId);
    }
}
