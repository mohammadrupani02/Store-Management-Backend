using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Interfaces;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [HttpPost("CreateProduct")]
        public async Task<ActionResult<ResponseProductDTO>> CreateProduct([FromForm] AddToStoreDTO addToStoreDTO)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: CreateProduct endpoint hit for StoreId: {StoreId}", storeId);

            try
            {
                var result = await _productService.CreateProductAsync(addToStoreDTO, storeId);

                if (!result.Success)
                {
                    _logger.LogWarning("Controller: Product creation failed - {Message}", result.Message);
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = result.Message
                    });
                }

                _logger.LogInformation("Controller: Product created successfully for StoreId: {StoreId}", storeId);
                return Ok(new ApiResponse<ProductDTO>
                {
                    Success = true,
                    Message = "Product created successfully",
                    Data = result.Product
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: An unexpected error occurred while creating product");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }

        [HttpGet("Category")]
        public async Task<ActionResult<List<string>>> GetCategory()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            try
            {
                var result = await _productService.GetCategory(storeId);

                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: An unexpected error occurred while creating product");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }

        } 

        [HttpGet("Inventory")]
        public async Task<ActionResult<InventoryResponseDTO>> GetInventory()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: GetInventory called for StoreId: {StoreId}", storeId);

            try
            {
                var response = await _productService.GetInventoryAsync(storeId);

                if (response is null)
                {
                    _logger.LogWarning("Controller: No store found with StoreId: {StoreId}",storeId);
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"No store with Id {storeId} found"
                    });
                }

                _logger.LogInformation("Controller: Inventory retrieved successfully for StoreId: {StoreId}", storeId);
                return Ok(new ApiResponse<InventoryResponseDTO>
                {
                    Success = true,
                    Message = "Inventory Retrieved Successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while retrieving inventory for StoreId: {StoreId}", storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpGet("Inventory/ByCategory/{categoryName}")]
        public async Task<ActionResult<ProductByCategoryDTO>> GetProductByCategory(string categoryName)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: GetProductByCategory called for StoreId: {StoreId}, CategoryName: {CategoryName}", storeId, categoryName);

            try
            {
                var response = await _productService.GetProductByCategoryAsync(storeId, categoryName);

                if (response is null)
                {
                    _logger.LogWarning("Controller: No products found for StoreId: {StoreId} in Category: {CategoryName}", storeId, categoryName);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"No such category {categoryName} exists or no product is there in the {categoryName} category"
                    });
                }

                _logger.LogInformation("Controller: Products retrieved successfully for StoreId: {StoreId} in Category: {CategoryName}", storeId, categoryName);
                
                return Ok(new ApiResponse<ProductByCategoryDTO>
                {
                    Success = true,
                    Message = "Products retrieved successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while retrieving products by category for StoreId: {StoreId}", storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpGet("Inventory/ByProduct/{productName}")]
        public async Task<ActionResult<ProductInfoDTO>> GetProductByProductName(string productName)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: GetProductByProductName called for StoreId: {StoreId}, ProductName: {ProductName}", storeId,productName);

            try
            {
                var response = await _productService.GetProductByProductNameAsync(storeId, productName);

                if (response is null)
                {
                    _logger.LogWarning("Controller: No product found with name '{ProductName}' in StoreId: {StoreId}", productName, storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"No product with name {productName} found"
                    });
                }

                _logger.LogInformation("Controller: Product '{ProductName}' retrieved successfully for StoreId: {StoreId}", productName, storeId);
                return Ok(new ApiResponse<ProductInfoDTO>
                {
                    Success = true,
                    Message = "Product retrieved successfully",
                    Data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while retrieving product '{ProductName}' for StoreId: {StoreId}", productName, storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpPut("UpdateProductInStore/{productId}")]
        public async Task<IActionResult> UpdateProductInStore(UpdateProductDTO updateProductDTO, int productId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: UpdateProductInStore called for StoreId: {StoreId}, ProductId: {ProductId}", storeId, productId);

            if (updateProductDTO.ProductId != productId)
            {
                _logger.LogWarning("Controller: ProductId mismatch. Expected: {ProductId}, Received: {RequestedProductId}", productId, updateProductDTO.ProductId);
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Product Id doesn't match"
                });
            }

            try
            {
                var response = await _productService.UpdateProductInStoreAsync(updateProductDTO, storeId);

                if (response is null)
                {
                    _logger.LogWarning("Controller: Product with ProductId {ProductId} not found in StoreId {StoreId}", productId, storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Product with {productId} not found"
                    });
                }

                _logger.LogInformation("Controller: Product with ProductId {ProductId} updated successfully in StoreId {StoreId}", productId, storeId);

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while updating ProductId {ProductId} in StoreId {StoreId}", productId, storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }


        [HttpDelete("DeleteProductFromStore/{productId}")]
        public async Task<IActionResult> DeleteProductFromStore(int productId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int storeId))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Unauthorized Access: StoreId not found in the token"
                });
            }

            _logger.LogInformation("Controller: DeleteProductFromStore called for StoreId: {StoreId}, ProductId: {ProductId}", storeId, productId);

            try
            {
                var response = await _productService.DeleteProductFromStoreAsync(storeId, productId);

                if (response is null)
                {
                    _logger.LogWarning("Controller: Product with ProductId {ProductId} not found in StoreId {StoreId}", productId, storeId);
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Product with Id {productId} not found"
                    });
                }

                _logger.LogInformation("Controller: Product with ProductId {ProductId} deleted successfully from StoreId {StoreId}", productId, storeId);
                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller: Unexpected error occurred while deleting ProductId {ProductId} from StoreId {StoreId}", productId, storeId);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An unexpeccted error occured"
                });
            }
        }

    }
}
