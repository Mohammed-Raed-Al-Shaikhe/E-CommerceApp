using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;
    public DashboardService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<SalesDashboardResponse>> GetSalesDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var delivered = _uow.Orders.Query(o => o.Status == OrderStatus.Delivered && o.DeliveryDate.HasValue);
        var daily = await delivered.Where(o => o.DeliveryDate >= now.AddDays(-30)).GroupBy(o => o.DeliveryDate!.Value.Date).Select(g => new DailySalesPoint { Day = g.Key.ToString("dd-MM"), Total = g.Sum(o => o.TotalPrice) }).ToListAsync();
        var monthly = await delivered.Where(o => o.DeliveryDate >= now.AddMonths(-12)).GroupBy(o => new { o.DeliveryDate!.Value.Year, o.DeliveryDate.Value.Month }).Select(g => new MonthlySalesPoint { Month = $"{g.Key.Month}/{g.Key.Year}", Total = g.Sum(o => o.TotalPrice) }).ToListAsync();
        var dailyOrders = await delivered.Where(o => o.DeliveryDate >= now.AddDays(-30)).GroupBy(o => o.DeliveryDate!.Value.Date).Select(g => new DailyOrdersPoint { Day = g.Key.ToString("dd-MM"), Count = g.Count() }).ToListAsync();
        var monthlyOrders = await delivered.Where(o => o.DeliveryDate >= now.AddMonths(-12)).GroupBy(o => new { o.DeliveryDate!.Value.Year, o.DeliveryDate.Value.Month }).Select(g => new MonthlyOrdersPoint { Month = $"{g.Key.Month}/{g.Key.Year}", Count = g.Count() }).ToListAsync();
        var activeRaw = await _uow.Orders.Query(o => o.Status == OrderStatus.New || o.Status == OrderStatus.Confirmed).GroupBy(o => o.Status).Select(g => new { Status = g.Key.ToString(), Count = g.Count() }).ToListAsync();
        var total = activeRaw.Sum(a => a.Count);
        var active = activeRaw.Select(a => new ActiveOrderStatusPoint { Status = a.Status, Count = a.Count, Percentage = total > 0 ? Math.Round((double)a.Count / total * 100, 1) : 0 }).ToList();
        return ApiResponse<SalesDashboardResponse>.Ok(new SalesDashboardResponse { DailySales = daily, MonthlySales = monthly, DailyOrders = dailyOrders, MonthlyOrders = monthlyOrders, ActiveOrders = active });
    }

    public async Task<ApiResponse<ProductsDashboardResponse>> GetProductsDashboardAsync(int? productId = null)
    {
        var now = DateTime.UtcNow;
        var topProducts = await _uow.OrderDetails.Query().Include(d => d.Product).GroupBy(d => new { d.ProductId, d.Product.NameEn }).OrderByDescending(g => g.Sum(d => d.Quantity)).Take(10).Select(g => new TopProductPoint { ProductName = g.Key.NameEn, TotalQuantity = g.Sum(d => d.Quantity) }).ToListAsync();
        var topCats = await _uow.OrderDetails.Query().Include(d => d.Product).ThenInclude(p => p.Category).GroupBy(d => new { d.Product.CategoryId, d.Product.Category.NameEn }).OrderByDescending(g => g.Sum(d => d.Quantity)).Take(10).Select(g => new TopCategoryPoint { CategoryName = g.Key.NameEn, TotalQuantity = g.Sum(d => d.Quantity) }).ToListAsync();
        var trending = await _uow.OrderDetails.Query().Include(d => d.Product).Where(d => d.Order.OrderDate >= now.AddDays(-7)).GroupBy(d => new { d.ProductId, d.Product.NameEn }).OrderByDescending(g => g.Sum(d => d.Quantity)).Take(10).Select(g => new TopProductPoint { ProductName = g.Key.NameEn, TotalQuantity = g.Sum(d => d.Quantity) }).ToListAsync();
        List<ProductSalesPoint> sales = [];
        if (productId.HasValue) sales = await _uow.OrderDetails.Query(d => d.ProductId == productId.Value).Where(d => d.Order.OrderDate >= now.AddDays(-30)).GroupBy(d => d.Order.OrderDate.Date).Select(g => new ProductSalesPoint { Day = g.Key.ToString("dd-MM"), Quantity = g.Sum(d => d.Quantity) }).ToListAsync();
        return ApiResponse<ProductsDashboardResponse>.Ok(new ProductsDashboardResponse { TopProducts = topProducts, TopCategories = topCats, TrendingProducts = trending, ProductSales = sales });
    }
}
