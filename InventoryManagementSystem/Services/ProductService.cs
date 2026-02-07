using System.Reflection.Metadata.Ecma335;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Interfaces;
using InventoryManagementSystem.Models.DTOS;
using InventoryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<ProductService> _logger;
        private readonly Cloudinary _cloudinary;

        public ProductService(AppDBContext context, ILogger<ProductService> logger, Cloudinary cloudinary)  
        {
            _context = context;
            _logger = logger;
            _cloudinary = cloudinary;
        }

        public async Task<ResponseProductDTO> CreateProductAsync(AddToStoreDTO addToStoreDTO, int storeId)
        {
            _logger.LogInformation("Service: Starting product creation process for StoreId: {StoreId}", storeId);

            var store = await _context.Stores.FindAsync(storeId);
            if (store == null)
            {
                _logger.LogWarning("Service: No store found with StoreId: {StoreId}", storeId);
                return new ResponseProductDTO
                {
                    Success = false,
                    Message = "No store found"
                };
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == addToStoreDTO.CategoryName);

            if (category == null)
            {
                _logger.LogInformation("Service: Category '{CategoryName}' not found. Creating new category.", addToStoreDTO.CategoryName);
                category = new Category { CategoryName = addToStoreDTO.CategoryName };
                await _context.Categories.AddAsync(category);
                await _context.SaveChangesAsync();
            }

            string? imageBase64 = null;

            if (addToStoreDTO.Image != null)
            {
                imageBase64 = await UploadImageAsync(addToStoreDTO.Image);
            }

            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductName == addToStoreDTO.ProductName && p.StoreId == storeId);

            if (existingProduct == null)
            {
                _logger.LogInformation("Service: Adding new product '{ProductName}' to store '{StoreName}'", addToStoreDTO.ProductName, store.StoreName);
                var newProduct = new Product
                {
                    ImageUrl = imageBase64,
                    ProductName = addToStoreDTO.ProductName,
                    ProductPerUnitCostPrice = addToStoreDTO.ProductPerUnitCostPrice,
                    ProductPerUnitSellPrice = addToStoreDTO.ProductPerUnitSellPrice,
                    ProductQuantity = addToStoreDTO.ProductQuantity,
                    StoreId = storeId,
                    CategoryId = category.CategoryId
                };

                await _context.Products.AddAsync(newProduct);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Service: Product '{ProductName}' added successfully", newProduct.ProductName);

                return new ResponseProductDTO
                {
                    Success = true,
                    Message = "Product added to store successfully",
                    Product = new ProductDTO
                    {
                        ImageUrl= newProduct.ImageUrl,
                        ProductId = newProduct.ProductId,
                        StoreName = store.StoreName,
                        CategoryName = category.CategoryName,
                        ProductName = newProduct.ProductName,
                        ProductPerUnitCostPrice = newProduct.ProductPerUnitCostPrice,
                        ProductPerUnitSellPrice = newProduct.ProductPerUnitSellPrice,
                        Quantity = newProduct.ProductQuantity
                    }
                };
            }
            else
            {
                if (existingProduct.ProductPerUnitCostPrice == addToStoreDTO.ProductPerUnitCostPrice &&
                    existingProduct.ProductPerUnitSellPrice == addToStoreDTO.ProductPerUnitSellPrice)
                {
                    existingProduct.ProductQuantity += addToStoreDTO.ProductQuantity;
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Service: Updated quantity of existing product '{ProductName}' in store '{StoreName}'", existingProduct.ProductName, store.StoreName);

                    return new ResponseProductDTO
                    {
                        Success = true,
                        Message = "Product quantity updated successfully",
                        Product = new ProductDTO
                        {
                            ImageUrl = existingProduct.ImageUrl,
                            ProductId = existingProduct.ProductId,
                            StoreName = store.StoreName,
                            CategoryName = category.CategoryName,
                            ProductName = existingProduct.ProductName,
                            ProductPerUnitCostPrice = existingProduct.ProductPerUnitCostPrice,
                            ProductPerUnitSellPrice = existingProduct.ProductPerUnitSellPrice,
                            Quantity = existingProduct.ProductQuantity
                        }
                    };
                }
                else
                {
                    _logger.LogInformation("Service: Existing product with different pricing found. Creating new product with name '{ProductName}'", addToStoreDTO.ProductName);

                    var newProduct = new Product
                    {
                        ImageUrl = imageBase64,
                        ProductName = addToStoreDTO.ProductName,
                        ProductPerUnitCostPrice = addToStoreDTO.ProductPerUnitCostPrice,
                        ProductPerUnitSellPrice = addToStoreDTO.ProductPerUnitSellPrice,
                        ProductQuantity = addToStoreDTO.ProductQuantity,
                        StoreId = storeId,
                        CategoryId = category.CategoryId
                    };

                    await _context.Products.AddAsync(newProduct);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Service: New product with updated pricing added for '{ProductName}'", newProduct.ProductName);

                    return new ResponseProductDTO
                    {
                        Success = true,
                        Message = "New product with updated pricing added to store",
                        Product = new ProductDTO
                        {
                            ImageUrl = newProduct.ImageUrl,
                            ProductId = newProduct.ProductId,
                            StoreName = store.StoreName,
                            CategoryName = category.CategoryName,
                            ProductName = newProduct.ProductName,
                            ProductPerUnitCostPrice = newProduct.ProductPerUnitCostPrice,
                            ProductPerUnitSellPrice = newProduct.ProductPerUnitSellPrice,
                            Quantity = newProduct.ProductQuantity
                        }
                    };
                }
            }
        }


        public async Task<InventoryResponseDTO> GetInventoryAsync(int storeId)
        {
            _logger.LogInformation("Service: Fetching inventory for StoreId: {StoreId}", storeId);

            var store = await _context.Stores
                .Include(i => i.Products)
                .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(i => i.StoreId == storeId);

            if (store is null)
            {
                _logger.LogWarning("Service: No store found with StoreId: {StoreId}", storeId);
                return null;
            }

            _logger.LogInformation("Service: Store and products retrieved for StoreId: {StoreId}", storeId);

            var response = new InventoryResponseDTO
            {
                StoreName = store.StoreName,
                Categories = store.Products
                    .GroupBy(p => p.Category.CategoryName)
                    .Select(i => new CategoryGroupDTO
                    {
                        Category = i.Key,
                        Products = i.Select(p => new ProductInfoDTO
                        {
                            ProductId = p.ProductId,
                            ImageUrl = p.ImageUrl,
                            ProductName = p.ProductName,
                            ProductPerUnitCostPrice = p.ProductPerUnitCostPrice,
                            ProductPerUnitSellPrice = p.ProductPerUnitSellPrice,
                            ProductQuantity = p.ProductQuantity
                        }).ToList()
                    }).ToList()
            };

            _logger.LogInformation("Service: Inventory prepared successfully for StoreId: {StoreId}", storeId);
            return response;
        }

        public async Task<ProductByCategoryDTO> GetProductByCategoryAsync(int storeId, string categoryName)
        {
            _logger.LogInformation("Service: Fetching category '{CategoryName}' for StoreId: {StoreId}", categoryName, storeId);

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == categoryName);

            if (category is null)
            {
                _logger.LogWarning("Service: Category '{CategoryName}' not found", categoryName);
                return null;
            }

            _logger.LogInformation("Service: Category '{CategoryName}' found, fetching products", categoryName);

            var products = await _context.Products
                .Where(p => p.CategoryId == category.CategoryId && p.StoreId == storeId)
                .Select(p => new ProductInfoDTO
                {
                    ProductName = p.ProductName,
                    ProductPerUnitCostPrice = p.ProductPerUnitCostPrice,
                    ProductPerUnitSellPrice = p.ProductPerUnitSellPrice,
                    ProductQuantity = p.ProductQuantity
                }).ToListAsync();

            if (!products.Any())
            {
                _logger.LogWarning("Service: No products found in category '{CategoryName}' for StoreId: {StoreId}", categoryName, storeId);
                return null;
            }

            _logger.LogInformation("Service: Retrieved {Count} products for category '{CategoryName}' in StoreId: {StoreId}", products.Count, categoryName, storeId);

            return new ProductByCategoryDTO
            {
                CategoryName = category.CategoryName,
                Products = products
            };
        }


        public async Task<ProductInfoDTO> GetProductByProductNameAsync(int storeId, string productName)
        {
            _logger.LogInformation("Service: Fetching product '{ProductName}' for StoreId: {StoreId}", productName, storeId);

            var product = await _context.Products
                .Where(i => i.StoreId == storeId && i.ProductName == productName)
                .Select(i => new ProductInfoDTO
                {
                    ProductName = i.ProductName,
                    ProductPerUnitCostPrice = i.ProductPerUnitCostPrice,
                    ProductPerUnitSellPrice = i.ProductPerUnitSellPrice,
                    ProductQuantity = i.ProductQuantity
                }).FirstOrDefaultAsync();

            if (product is null)
            {
                _logger.LogWarning("Service: No product named '{ProductName}' found in StoreId: {StoreId}", productName, storeId);
                return null;
            }

            _logger.LogInformation("Service: Product '{ProductName}' retrieved successfully from StoreId: {StoreId}", productName, storeId);
            return product;
        }


        public async Task<string> UpdateProductInStoreAsync(UpdateProductDTO updateProductDTO, int storeId)
        {
            _logger.LogInformation("Service: Updating product with ProductId {ProductId} in StoreId {StoreId}", updateProductDTO.ProductId, storeId);

            var product = await _context.Products
                .FirstOrDefaultAsync(i => i.StoreId == storeId && i.ProductId == updateProductDTO.ProductId);

            if (product is null)
            {
                _logger.LogWarning("Service: Product with ProductId {ProductId} not found in StoreId {StoreId}", updateProductDTO.ProductId, storeId);
                return null;
            }

            product.ProductName = updateProductDTO.ProductName;
            product.ProductPerUnitCostPrice = updateProductDTO.ProductPerUnitCostPrice;
            product.ProductPerUnitSellPrice = updateProductDTO.ProductPerUnitSellPrice;
            product.ProductQuantity = updateProductDTO.ProductQuantity;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Service: Product with ProductId {ProductId} successfully updated in StoreId {StoreId}", updateProductDTO.ProductId, storeId);
            return "Product Updated";
        }


        public async Task<string> DeleteProductFromStoreAsync(int storeId, int productId)
        {
            _logger.LogInformation("Service: Deleting product with ProductId {ProductId} from StoreId {StoreId}", productId, storeId);

            var product = await _context.Products
                .FirstOrDefaultAsync(i => i.StoreId == storeId && i.ProductId == productId);

            if (product is null)
            {
                _logger.LogWarning("Service: Product with ProductId {ProductId} not found in StoreId {StoreId}", productId, storeId);
                return null;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Service: Product with ProductId {ProductId} successfully deleted from StoreId {StoreId}", productId, storeId);
            return "Deleted";
        }

        public async Task<List<string>> GetCategory(int storeId)
        {
            var categoryIds = await _context.Products.Where(i => i.StoreId == storeId).Select(p => p.CategoryId).Distinct().ToListAsync();

            if (categoryIds is null) { return null; }

            var categoryNames = await _context.Categories
        .Where(c => categoryIds.Contains(c.CategoryId))
        .Select(c => c.CategoryName)
        .ToListAsync();

            return categoryNames;

        }

        public async Task<string> ConvertImageToBase64Async(IFormFile? image)
        {
            if (image == null || image.Length == 0)
                return null;

            using (var memoryStream = new MemoryStream())
            {
                await image.CopyToAsync(memoryStream); 
                var bytes = memoryStream.ToArray();   
                var base64 = Convert.ToBase64String(bytes); 
                var mimeType = image.ContentType;     
                return $"data:{mimeType};base64,{base64}";
            }
        }

        public async Task<string> UploadImageAsync(IFormFile? image)
        {
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(image.FileName, image.OpenReadStream())
            };
            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl.AbsoluteUri;
        }
    }
}
