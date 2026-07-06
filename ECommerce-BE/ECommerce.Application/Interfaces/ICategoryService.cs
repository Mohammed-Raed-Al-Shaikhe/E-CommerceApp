using ECommerce.Domain.DTOs.Requests.Category;
using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface ICategoryService
{
    Task<ApiResponse<List<CategoryResponse>>> GetAllAsync(bool? isActive = null);
    Task<ApiResponse<CategoryResponse>> GetByIdAsync(int id);
    Task<ApiResponse<CategoryResponse>> CreateAsync(CreateCategoryRequest request);
    Task<ApiResponse<CategoryResponse>> UpdateAsync(int id, UpdateCategoryRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
