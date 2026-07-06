using ECommerce.Domain.DTOs.Responses;
namespace ECommerce.Application.Interfaces;
public interface IDashboardService
{
    Task<ApiResponse<SalesDashboardResponse>> GetSalesDashboardAsync();
    Task<ApiResponse<ProductsDashboardResponse>> GetProductsDashboardAsync(int? productId = null);
}
