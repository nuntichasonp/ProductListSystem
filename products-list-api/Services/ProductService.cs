using Microsoft.EntityFrameworkCore;
using products_list_api.Data;
using products_list_api.Model;
using products_list_api.Model.DTOs;
using products_list_api.Model.Responses;

namespace products_list_api.Services
{
   
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<List<ProductResponse>>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Code = p.Code,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();

            return ApiResponse<List<ProductResponse>>.SuccessResponse(products, "Products retrieved successfully");
        }

        public async Task<ApiResponse<ProductResponse>> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return ApiResponse<ProductResponse>.ErrorResponse("Product not found");

            var response = new ProductResponse
            {
                Id = product.Id,
                Code = product.Code,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };

            return ApiResponse<ProductResponse>.SuccessResponse(response, "Product retrieved successfully");
        }

        public async Task<ApiResponse<ProductResponse>> CreateProductAsync(CreateProductRequest request)
        {
            if (!IsValidProductCode(request.Code))
                return ApiResponse<ProductResponse>.ErrorResponse("Invalid product code format");

            var exists = await _context.Products.AnyAsync(p => p.Code == request.Code);
            if (exists)
                return ApiResponse<ProductResponse>.ErrorResponse("Product code already exists");

            var product = new Product
            {
                Code = request.Code.ToUpper(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var response = new ProductResponse
            {
                Id = product.Id,
                Code = product.Code,
                CreatedAt = product.CreatedAt
            };

            return ApiResponse<ProductResponse>.SuccessResponse(response, "Product created successfully");
        }

        public async Task<ApiResponse<ProductResponse>> UpdateProductAsync(UpdateProductRequest request)
        {
            var product = await _context.Products.FindAsync(request.Id);
            if (product == null)
                return ApiResponse<ProductResponse>.ErrorResponse("Product not found");

            if (!IsValidProductCode(request.Code))
                return ApiResponse<ProductResponse>.ErrorResponse("Invalid product code format");

            var exists = await _context.Products.AnyAsync(p => p.Code == request.Code && p.Id != request.Id);
            if (exists)
                return ApiResponse<ProductResponse>.ErrorResponse("Product code already exists");

            product.Code = request.Code.ToUpper();
            product.UpdatedAt = DateTime.UtcNow;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            var response = new ProductResponse
            {
                Id = product.Id,
                Code = product.Code,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };

            return ApiResponse<ProductResponse>.SuccessResponse(response, "Product updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return ApiResponse<bool>.ErrorResponse("Product not found");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Product deleted successfully");
        }

        public async Task<ApiResponse<CheckCodeResponse>> CheckProductCodeAsync(string code)
        {
            var exists = await _context.Products.AnyAsync(p => p.Code == code.ToUpper());

            var response = new CheckCodeResponse
            {
                Exists = exists,
                Code = code.ToUpper()
            };

            return ApiResponse<CheckCodeResponse>.SuccessResponse(response, "Code check completed");
        }

        private static bool IsValidProductCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 35)
                return false;

            var pattern = @"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$";
            return System.Text.RegularExpressions.Regex.IsMatch(code, pattern);
        }

        
    }

}
