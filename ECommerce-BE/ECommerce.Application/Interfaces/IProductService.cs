using ECommerce.Domain.DTOs.Requests.Product;
using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface IProductService
{
    Task<ApiResponse<List<ProductResponse>>> GetAllAsync(int? categoryId, int? brandId, bool? isAvailable, string? userId);
    Task<ApiResponse<ProductResponse>> GetByIdAsync(int id, string? userId);
    Task<ApiResponse<List<ProductResponse>>> SearchAsync(string keyword, string? userId);
    Task<ApiResponse<List<ProductResponse>>> GetByCategoryAsync(int categoryId, string? userId);
    Task<ApiResponse<List<ProductResponse>>> GetRelatedAsync(int productId, string? userId);
    Task<ApiResponse<List<ReviewResponse>>> GetReviewsAsync(int productId);
    Task<ApiResponse<ProductResponse>> CreateAsync(CreateProductRequest request, string modifiedBy);
    Task<ApiResponse<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request, string modifiedBy);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
