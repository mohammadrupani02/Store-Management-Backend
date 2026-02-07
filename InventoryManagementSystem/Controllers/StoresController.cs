using System.Net.WebSockets;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Messaging.ServiceBus;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Interfaces;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace InventoryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoresController : ControllerBase
    {
        private readonly IStoreService _storeService;
        private readonly ILogger<StoresController> _logger;
        private readonly IConfiguration _config;
        public StoresController(IStoreService storeService, ILogger<StoresController> logger, IConfiguration config)
        {
            _storeService = storeService;
            _logger = logger;
            _config = config;
        }

        [HttpPost("RegisterStore")]
        public async Task<ActionResult<ResponseStoreDTO>> RegisterStore(RegisterStoreDTO registerStoreDTO)
        {
            _logger.LogInformation("Controller: Received request to register store with Email: {Email}", registerStoreDTO.StoreEmail);

            try
            {
                var response = await _storeService.CreateStoreAsync(registerStoreDTO);

                if (response is null)
                {
                    _logger.LogWarning("Controller: Store registration failed. Email already exists: {Email}", registerStoreDTO.StoreEmail);
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Email already exists"
                    });
                }

                //var connectionString = _config["ConnectionStrings:ServiceBusConnection"];
                //var queue = "welcome-email-queue";
                //var client = new ServiceBusClient(connectionString);
                //var sender = client.CreateSender(queue);

                //var messageBody = JsonSerializer.Serialize(response);
                //var message = new ServiceBusMessage(messageBody);

                //await sender.SendMessageAsync(message);

                _logger.LogInformation("Controller: Store registered successfully with Email: {Email}", response.StoreEmail);
                return Ok(new ApiResponse<ResponseStoreDTO>
                {
                    Success = true,
                    Message = "Store Registered Successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while registering store with Email: {Email}", registerStoreDTO.StoreEmail);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpected error occured"
                });
            }
        }


        [HttpPost("LoginStore")]
        public async Task<IActionResult> LoginStore(LoginStoreDTO loginStoreDTO)
        {
            _logger.LogInformation("Controller: Login attempt started for Store Email: {Email}", loginStoreDTO.StoreEmail);

            try
            {
                var response = await _storeService.LoginStoreAsync(loginStoreDTO);

                if (response is null)
                {
                    _logger.LogWarning("Controller: Login failed for Store Email: {Email}. Invalid credentials.", loginStoreDTO.StoreEmail);
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid email or password"
                    });
                }

                _logger.LogInformation("Controller: Login successful for Store Email: {Email}", loginStoreDTO.StoreEmail);
                return Ok(new ApiResponse<LoginResponseStoreDTO>
                {
                    Success = true,
                    Message = "Login Successful",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error during login for Store Email: {Email}", loginStoreDTO.StoreEmail);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpPut("UpdateStore")]
        [Authorize]
        public async Task<IActionResult> UpdateStore([FromBody] UpdateStoreDTO updateStoreDTO)
        {
            if(!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value,out int storeId)){
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: Received request to update the store for StoreId : {StoreId}",storeId);

            try
            {
                var result = await _storeService.UpdateStoreAsync(storeId, updateStoreDTO);

                if (result == "StoreNotFound")
                {
                    _logger.LogWarning("Controller: No store found with StoreId: {StoreId}", storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Store with ID {storeId} not found."
                    });
                }
                else if (result == "InvalidPassword")
                {
                    _logger.LogWarning("Controller: Invalid Password for StoreId: {StoreId}", storeId);
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid password."
                    });
                }

                _logger.LogInformation("Controler: Store Updated Successfully for StoreId : {StoreId}", storeId);
                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = result
                });
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error during login for Store Email: {Email}", updateStoreDTO.StoreEmail);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpGet("GetAllCustomers")]
        [Authorize]
        public async Task<ActionResult<StoreCustomerDTO>> GetAllCustomers()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: Received request to get all customers for StoreId: {StoreId}", storeId);

            try
            {
                var response = await _storeService.GetAllCustomersAsync(storeId);

                if (response is null)
                {
                    _logger.LogWarning("Controller: No store found with StoreId: {StoreId}", storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"No store with Id {storeId} found"
                    });
                }

                _logger.LogInformation("Controller: Successfully retrieved customers for StoreId: {StoreId}", storeId);
                return Ok(new ApiResponse<StoreCustomerDTO>
                {
                    Success = true,
                    Message = "Successfully retrieved customers",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while getting customers for StoreId: {StoreId}", storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }

    }
}
