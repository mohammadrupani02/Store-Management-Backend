using InventoryManagementSystem.Data;
using InventoryManagementSystem.Interfaces;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<OrderService> _logger;
        public OrderService(AppDBContext context, ILogger<OrderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ResponseOrderDTO> CreateOrderAsync(int storeId, CreateOrderDTO createOrderDTO)
        {
            _logger.LogInformation("Service: Starting CreateOrderAsync for StoreId {StoreId}", storeId);

            var validOrderList = new List<OrderDetail>();

            foreach (var item in createOrderDTO.OrderItemDTOs)
            {
                _logger.LogInformation("Service: Checking availability for ProductId {ProductId} with Quantity {Quantity}", item.ProductId, item.Quantity);

                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == item.ProductId && p.StoreId == storeId);

                if (product is null || product.ProductQuantity < item.Quantity)
                {
                    _logger.LogWarning("Service: ProductId {ProductId} is either unavailable or does not have sufficient quantity", item.ProductId);
                    return null;
                }

                product.ProductQuantity -= item.Quantity;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Service: Deducted {Quantity} from ProductId {ProductId}. Remaining: {RemainingQuantity}", item.Quantity, product.ProductId, product.ProductQuantity);

                validOrderList.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PricePerUnit = product.ProductPerUnitSellPrice
                });
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerContactNumber == createOrderDTO.CustomerDTO.CustomerContactNumber);

            if (customer is null)
            {
                customer = new Customer
                {
                    CustomerName = createOrderDTO.CustomerDTO.CustomerName,
                    CustomerContactNumber = createOrderDTO.CustomerDTO.CustomerContactNumber
                };

                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Service: New customer created with ContactNumber {ContactNumber}", customer.CustomerContactNumber);
            }

            var storeCustomer = await _context.StoreCustomers
                .FirstOrDefaultAsync(sc => sc.CustomerID == customer.CustomerId && sc.StoreID == storeId);

            if (storeCustomer is null)
            {
                storeCustomer = new StoreCustomer
                {
                    StoreID = storeId,
                    CustomerID = customer.CustomerId,
                    LoyaltyCount = 1
                };

                await _context.StoreCustomers.AddAsync(storeCustomer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Service: Linked customer {CustomerId} to Store {StoreId}", customer.CustomerId, storeId);
            }
            else
            {
                storeCustomer.LoyaltyCount++;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Service: Existing customer loyalty count updated for CustomerId {CustomerId}", customer.CustomerId);
            }

            var order = new Order
            {
                CustomerId = customer.CustomerId,
                StoreId = storeId,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                OrderDetails = validOrderList
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Service: Order created with OrderId {OrderId}", order.OrderId);

            var orderDetails = await _context.OrderDetails
                .Where(od => od.OrderId == order.OrderId)
                .Include(od => od.Product)
                .ToListAsync();

            var response = new ResponseOrderDTO
            {
                OrderId = order.OrderId,
                CustomerName = customer.CustomerName,
                ContactNumber = customer.CustomerContactNumber,
                OrderDate = order.OrderDate,
                OrderItems = orderDetails.Select(od => new ResponseItemDTO
                {
                    ProductName = od.Product.ProductName,
                    Quantity = od.Quantity,
                    UnitPrice = od.PricePerUnit,
                    SubTotal = od.Quantity * od.PricePerUnit
                }).ToList(),
                TotalAmount = orderDetails.Sum(od => od.Quantity * od.PricePerUnit)
            };

            _logger.LogInformation("Service: Order response generated successfully for OrderId {OrderId}", order.OrderId);
            return response;
        }



        public async Task<OrderHistoryResponseDTO> GetOrderHistoryAsync(int storeId, string customerContactNumber)
        {
            _logger.LogInformation("Service: Starting order history retrieval for StoreId {StoreId}, Contact {Contact}",
                storeId, customerContactNumber);

            var storeCustomer = await _context.StoreCustomers
                .Include(sc => sc.Customer)
                .FirstOrDefaultAsync(sc =>
                    sc.StoreID == storeId &&
                    sc.Customer.CustomerContactNumber == customerContactNumber);

            if (storeCustomer is null)
            {
                _logger.LogWarning("Service: Customer with contact {Contact} not found in StoreId {StoreId}",
                    customerContactNumber, storeId);
                return null;
            }

            var customer = storeCustomer.Customer;

            _logger.LogInformation("Service: Found CustomerId {CustomerId}, Name: {CustomerName}",
                customer.CustomerId, customer.CustomerName);

            var orders = await _context.Orders
                .Where(o => o.CustomerId == customer.CustomerId && o.StoreId == storeId)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .ToListAsync();

            _logger.LogInformation("Service: Retrieved {Count} orders for CustomerId {CustomerId}",
                orders.Count, customer.CustomerId);

            var orderHistory = orders.Select(order => new OrderHistoryDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Items = order.OrderDetails.Select(od => new ItemDTO
                {
                    ProductName = od.Product.ProductName,
                    Quantity = od.Quantity,
                    PricePerUnit = od.PricePerUnit,
                    Subtotal = od.Quantity * od.PricePerUnit
                }).ToList(),
                TotalAmount = order.OrderDetails.Sum(od => od.Quantity * od.PricePerUnit)
            }).ToList();

            var totalRevenue = orderHistory.Sum(o => o.TotalAmount);

            _logger.LogInformation("Service: Total revenue for CustomerId {CustomerId} is {Revenue}",
                customer.CustomerId, totalRevenue);

            return new OrderHistoryResponseDTO
            {
                CustomerName = customer.CustomerName,
                ContactNumber = customer.CustomerContactNumber,
                OrderHistory = orderHistory,
                TotalRevenue = totalRevenue
            };
        }
    }
}
