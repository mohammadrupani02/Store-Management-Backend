using InventoryManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Features;
using System.Net.WebSockets;
using InventoryManagementSystem.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace InventoryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpPost("CreateOrder")]
        public async Task<ActionResult<ResponseOrderDTO>> CreateOrder([FromBody] CreateOrderDTO createOrderDTO)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: CreateOrder called for StoreId {StoreId} by customer {CustomerName} ({CustomerContact})",
                storeId, createOrderDTO.CustomerDTO.CustomerName, createOrderDTO.CustomerDTO.CustomerContactNumber);

            try
            {
                var response = await _orderService.CreateOrderAsync(storeId,createOrderDTO);

                if (response is null)
                {
                    _logger.LogWarning("Controller: Order creation failed - one or more products are unavailable or have insufficient quantity for StoreId {StoreId}",
                        storeId);
                    return NotFound(new ApiResponse<string> 
                    { 
                        Success = false, 
                        Message = "One or more products are not available or have insufficient quantity." 
                    });
                }

                _logger.LogInformation("Controller: Order created successfully with OrderId {OrderId}", response.OrderId);
                return Ok(new ApiResponse<ResponseOrderDTO>
                {
                    Success = true,
                    Message = "Order created successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while creating order for StoreId {StoreId}", storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpGet("OrderHistory/{customerContactNumber}")]
        public async Task<IActionResult> GetOrderHistory(string customerContactNumber)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: GetOrderHistory called for StoreId {StoreId} and CustomerContact {CustomerContact}",
                storeId, customerContactNumber);

            try
            {
                var response = await _orderService.GetOrderHistoryAsync(storeId, customerContactNumber);

                if (response is null)
                {
                    _logger.LogWarning("Controller: No customer found with contact {CustomerContact} in StoreId {StoreId}",
                        customerContactNumber, storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No customer found"
                    });
                }

                _logger.LogInformation("Controller: Order history fetched successfully for CustomerContact {CustomerContact} in StoreId {StoreId}",
                    customerContactNumber, storeId);
                return Ok(new ApiResponse<OrderHistoryResponseDTO>
                {
                    Success = true,
                    Message = "Order history fetched successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while getting order history for CustomerContact {CustomerContact}",
                    customerContactNumber);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }

    }
}
