using ECommerce.Domain.DTOs.Requests.Profile;
using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface ICustomerService
{
    Task<ApiResponse<List<CustomerResponse>>> GetAllAsync();
    Task<ApiResponse<CustomerResponse>> GetByIdAsync(string id);
    Task<ApiResponse<bool>> BanAsync(string id);
    Task<ApiResponse<bool>> ActivateAsync(string id);
    Task<ApiResponse<CustomerResponse>> UpdateProfileAsync(string userId, UpdateProfileRequest request);
    Task<ApiResponse<AddressResponse>> AddAddressAsync(string userId, AddAddressRequest request);
    Task<ApiResponse<bool>> DeleteAddressAsync(string userId, int addressId);
}
