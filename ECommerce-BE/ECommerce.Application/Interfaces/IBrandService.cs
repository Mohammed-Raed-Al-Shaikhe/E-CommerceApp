using ECommerce.Domain.DTOs.Requests.Brand;
using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface IBrandService
{
    Task<ApiResponse<List<BrandResponse>>> GetAllAsync(bool? isActive = null);
    Task<ApiResponse<BrandResponse>> GetByIdAsync(int id);
    Task<ApiResponse<BrandResponse>> CreateAsync(CreateBrandRequest request);
    Task<ApiResponse<BrandResponse>> UpdateAsync(int id, UpdateBrandRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
