using ECommerce.Domain.DTOs.Requests.Order;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Enums;
namespace ECommerce.Application.Interfaces;
public interface IOrderService
{
    Task<ApiResponse<List<OrderResponse>>> GetAllAsync();
    Task<ApiResponse<OrderResponse>> GetByIdAsync(int id);
    Task<ApiResponse<List<OrderResponse>>> GetByCustomerAsync(string customerId);
    Task<ApiResponse<OrderResponse>> CreateAsync(CreateOrderRequest request, string customerId);
    Task<ApiResponse<OrderResponse>> UpdateStatusAsync(int id, OrderStatus status);
    Task<ApiResponse<bool>> RemoveItemAsync(int orderId, int productId);
    Task<ApiResponse<bool>> CancelAsync(int id);
    Task<ApiResponse<bool>> AddReviewAsync(AddReviewRequest request, string customerId);
}
