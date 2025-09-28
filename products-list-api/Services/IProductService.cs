using products_list_api.Model.DTOs;
using products_list_api.Model.Responses;

namespace products_list_api.Services
{
    public interface IProductService
    {
        Task<ApiResponse<List<ProductResponse>>> GetAllProductsAsync();
        Task<ApiResponse<ProductResponse>> GetProductByIdAsync(int id);
        Task<ApiResponse<ProductResponse>> CreateProductAsync(CreateProductRequest request);
        Task<ApiResponse<ProductResponse>> UpdateProductAsync(UpdateProductRequest request);
        Task<ApiResponse<bool>> DeleteProductAsync(int id);
        Task<ApiResponse<CheckCodeResponse>> CheckProductCodeAsync(string code);
    }
}
