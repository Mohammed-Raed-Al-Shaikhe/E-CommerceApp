using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface IWishlistService
{
    Task<ApiResponse<List<ProductResponse>>> GetAsync(string userId);
    Task<ApiResponse<bool>> AddAsync(string userId, int productId);
    Task<ApiResponse<bool>> RemoveAsync(string userId, int productId);
    Task<ApiResponse<bool>> ToggleAsync(string userId, int productId);
}
