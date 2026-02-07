using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Interfaces;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace InventoryManagementSystem.Services
{
    public class StoreService : IStoreService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<StoreService> _logger;
        private readonly IConfiguration _config;

        public StoreService(AppDBContext context, ILogger<StoreService> logger, IConfiguration config)
        {
            _context = context;
            _logger = logger;
            _config = config;
        }

        public async Task<ResponseStoreDTO> CreateStoreAsync(RegisterStoreDTO registerStoreDTO)
        {
            _logger.LogInformation("Service: Checking if store Email '{Email}' already exists.", registerStoreDTO.StoreEmail);

            var existingStore = await _context.Stores.FirstOrDefaultAsync(i => i.StoreEmail == registerStoreDTO.StoreEmail);

            if (existingStore != null)
            {
                _logger.LogWarning("Service: Store email '{Email}' already exists. Cannot create store.", registerStoreDTO.StoreEmail);
                return null;
            }

            _logger.LogInformation("Service: Creating new store with Email '{Email}'.", registerStoreDTO.StoreEmail);

            var store = new Store()
            {
                StoreName = registerStoreDTO.StoreName,
                StoreEmail = registerStoreDTO.StoreEmail,
                StorePassword = BCrypt.Net.BCrypt.HashPassword(registerStoreDTO.StorePassword),
            };

            await _context.Stores.AddAsync(store);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Service: Store created and saved successfully. Email: {Email}", store.StoreEmail);

            var response = new ResponseStoreDTO()
            {
                StoreName = store.StoreName,
                StoreEmail = store.StoreEmail,
            };

            return response;
        }

        public async Task<LoginResponseStoreDTO> LoginStoreAsync(LoginStoreDTO loginStoreDTO)
        {
            _logger.LogInformation("Service: Checking store existence for Email: {Email}", loginStoreDTO.StoreEmail);

            var existingStore = await _context.Stores.FirstOrDefaultAsync(i => i.StoreEmail == loginStoreDTO.StoreEmail);

            if (existingStore is null)
            {
                _logger.LogWarning("Service: Store not found with Email: {Email}", loginStoreDTO.StoreEmail);
                return null;
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(loginStoreDTO.StorePassword, existingStore.StorePassword);

            if (!isValid)
            {
                _logger.LogWarning("Service: Incorrect password for Store Email: {Email}", loginStoreDTO.StoreEmail);
                return null;
            }

            _logger.LogInformation("Service: Login credentials verified successfully for Store Email: {Email}", loginStoreDTO.StoreEmail);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, existingStore.StoreId.ToString()),
                new Claim(ClaimTypes.Email,existingStore.StoreEmail)
            };

            var secretKey = _config["Jwt:SecretKey"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "InventoryManagementApi",
                audience: "InventoryManagementClient",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponseStoreDTO
            {
                Message = "Logged In",
                StoreName = existingStore.StoreName,
                StoreEmail = existingStore.StoreEmail,
                Token = jwt
            };
        }

        public async Task<string> UpdateStoreAsync(int storeId, UpdateStoreDTO updateStoreDTO)
        {
            _logger.LogInformation("Service: Attempting to update store with ID: {StoreId}", storeId);

            var store = await _context.Stores.FirstOrDefaultAsync(i => i.StoreId == storeId);

            if (store is null)
            {
                _logger.LogWarning("Service: Store not found with ID: {StoreId}", storeId);
                return "StoreNotFound";
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(updateStoreDTO.OldPassword, store.StorePassword);

            if (!isPasswordValid)
            {
                _logger.LogWarning("Service: Invalid password provided for store ID: {StoreId}", storeId);
                return "InvalidPassword";
            }

            store.StoreName = updateStoreDTO.StoreName;
            store.StoreEmail = updateStoreDTO.StoreEmail;
            store.StorePassword = BCrypt.Net.BCrypt.HashPassword(updateStoreDTO.NewPassword);


            await _context.SaveChangesAsync();

            _logger.LogInformation("Service: Successfully updated store details for ID: {StoreId}", storeId);
            return "Updated";
        }


        public async Task<StoreCustomerDTO> GetAllCustomersAsync(int storeId)
        {
            _logger.LogInformation("Service: Fetching store and related customers for StoreId: {StoreId}", storeId);

            var store = await _context.Stores
                .Include(s => s.StoreCustomers)
                .ThenInclude(sc => sc.Customer)
                .FirstOrDefaultAsync(s => s.StoreId == storeId);

            if (store is null)
            {
                _logger.LogWarning("Service: Store not found for StoreId: {StoreId}", storeId);
                return null;
            }

            _logger.LogInformation("Service: Store found. Retrieving customer revenue data for StoreId: {StoreId}", storeId);

            var customerWithRevenue = await _context.StoreCustomers
                .Where(sc => sc.StoreID == storeId)
                .Select(sc => new CustDTO
                {
                    CustomerName = sc.Customer.CustomerName,
                    CustomerContactNumber = sc.Customer.CustomerContactNumber,
                    LoyaltyCount = sc.LoyaltyCount,
                    Revenue = _context.Orders
                        .Where(o => o.CustomerId == sc.CustomerID && o.StoreId == storeId)
                        .SelectMany(o => o.OrderDetails)
                        .Sum(od => od.Quantity * od.PricePerUnit)
                })
                .ToListAsync();

            _logger.LogInformation("Service: Retrieved {Count} customers for StoreId: {StoreId}", customerWithRevenue.Count, storeId);

            return new StoreCustomerDTO
            {
                StoreName = store.StoreName,
                Customers = customerWithRevenue
            };
        }
    }
}
