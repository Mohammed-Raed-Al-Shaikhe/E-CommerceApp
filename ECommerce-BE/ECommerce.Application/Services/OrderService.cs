using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Requests.Order;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    public OrderService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<OrderResponse>>> GetAllAsync()
    {
        var orders = await FullQuery().ToListAsync();
        return ApiResponse<List<OrderResponse>>.Ok(orders.Select(Map).ToList());
    }

    public async Task<ApiResponse<OrderResponse>> GetByIdAsync(int id)
    {
        var o = await FullQuery().FirstOrDefaultAsync(o => o.Id == id);
        return o == null ? ApiResponse<OrderResponse>.Fail("Not found.") : ApiResponse<OrderResponse>.Ok(Map(o));
    }

    public async Task<ApiResponse<List<OrderResponse>>> GetByCustomerAsync(string customerId)
    {
        var orders = await FullQuery().Where(o => o.CustomerId == customerId).ToListAsync();
        return ApiResponse<List<OrderResponse>>.Ok(orders.Select(Map).ToList());
    }

    public async Task<ApiResponse<OrderResponse>> CreateAsync(CreateOrderRequest request, string customerId)
    {
        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
            CustomerId = customerId, Status = OrderStatus.New,
            DeliveryCity = request.DeliveryCity, DeliveryStreet = request.DeliveryStreet,
            DeliveryBuildingNumber = request.DeliveryBuildingNumber, CustomerNotes = request.CustomerNotes
        };
        foreach (var item in request.Items)
        {
            var product = await _uow.Products.GetByIdAsync(item.ProductId);
            if (product == null) return ApiResponse<OrderResponse>.Fail($"Product {item.ProductId} not found.");
            if (!product.IsAvailable) return ApiResponse<OrderResponse>.Fail($"'{product.NameEn}' is not available.");
            var net = product.Price * item.Quantity;
            order.OrderDetails.Add(new OrderDetail { ProductId = item.ProductId, UnitPrice = product.Price, TaxPercentage = product.TaxPercentage, Quantity = item.Quantity, NetPrice = net });
        }
        order.TotalPrice = order.OrderDetails.Sum(d => d.NetPrice);
        await _uow.Orders.AddAsync(order); await _uow.SaveChangesAsync();
        // TODO: Send confirmation email
        return ApiResponse<OrderResponse>.Ok(Map(order), "Order placed.");
    }

    public async Task<ApiResponse<OrderResponse>> UpdateStatusAsync(int id, OrderStatus status)
    {
        var order = await _uow.Orders.GetByIdAsync(id);
        if (order == null) return ApiResponse<OrderResponse>.Fail("Not found.");
        if (order.Status == OrderStatus.Cancelled) return ApiResponse<OrderResponse>.Fail("Cannot update cancelled order.");
        order.Status = status;
        if (status == OrderStatus.Delivered) order.DeliveryDate = DateTime.UtcNow;
        _uow.Orders.Update(order); await _uow.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<ApiResponse<bool>> RemoveItemAsync(int orderId, int productId)
    {
        var order = await _uow.Orders.Query(o => o.Id == orderId).Include(o => o.OrderDetails).FirstOrDefaultAsync();
        if (order == null) return ApiResponse<bool>.Fail("Not found.");
        if (order.Status != OrderStatus.New) return ApiResponse<bool>.Fail("Can only edit New orders.");
        var detail = order.OrderDetails.FirstOrDefault(d => d.ProductId == productId);
        if (detail == null) return ApiResponse<bool>.Fail("Item not in order.");
        _uow.OrderDetails.Remove(detail);
        order.TotalPrice = order.OrderDetails.Where(d => d.ProductId != productId).Sum(d => d.NetPrice);
        _uow.Orders.Update(order); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Item removed.");
    }

    public async Task<ApiResponse<bool>> CancelAsync(int id)
    {
        var order = await _uow.Orders.GetByIdAsync(id);
        if (order == null) return ApiResponse<bool>.Fail("Not found.");
        if (order.Status != OrderStatus.New) return ApiResponse<bool>.Fail("Only New orders can be cancelled.");
        order.Status = OrderStatus.Cancelled; _uow.Orders.Update(order); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Cancelled.");
    }

    public async Task<ApiResponse<bool>> AddReviewAsync(AddReviewRequest request, string customerId)
    {
        var order = await _uow.Orders.GetByIdAsync(request.OrderId);
        if (order == null || order.CustomerId != customerId) return ApiResponse<bool>.Fail("Order not found.");
        if (order.Status != OrderStatus.Delivered) return ApiResponse<bool>.Fail("Can only review delivered orders.");
        var exists = await _uow.Reviews.AnyAsync(r => r.OrderId == request.OrderId && r.ProductId == request.ProductId && r.CustomerId == customerId);
        if (exists) return ApiResponse<bool>.Fail("Already reviewed.");
        await _uow.Reviews.AddAsync(new Review { OrderId = request.OrderId, ProductId = request.ProductId, CustomerId = customerId, Rating = request.Rating, Feedback = request.Feedback });
        await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Review added.");
    }

    private IQueryable<Order> FullQuery() =>
        _uow.Orders.Query()
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product).ThenInclude(p => p.Images)
            .Include(o => o.Review);

    private static OrderResponse Map(Order o) => new()
    {
        Id = o.Id, OrderNumber = o.OrderNumber,
        CustomerName = $"{o.Customer?.FirstName} {o.Customer?.LastName}",
        CustomerPhone = o.Customer?.PhoneNumber ?? "", CustomerEmail = o.Customer?.Email ?? "",
        OrderDate = o.OrderDate, TotalPrice = o.TotalPrice, Status = o.Status,
        DeliveryCity = o.DeliveryCity, DeliveryStreet = o.DeliveryStreet, DeliveryBuildingNumber = o.DeliveryBuildingNumber,
        DeliveryDate = o.DeliveryDate, CustomerNotes = o.CustomerNotes,
        ReviewRating = o.Review?.Rating, ReviewFeedback = o.Review?.Feedback,
        Items = o.OrderDetails.Select(d => new OrderDetailResponse
        {
            ProductId = d.ProductId, ProductName = d.Product?.NameEn ?? "",
            ImageUrl = d.Product?.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl,
            UnitPrice = d.UnitPrice, TaxPercentage = d.TaxPercentage, Quantity = d.Quantity, NetPrice = d.NetPrice
        }).ToList()
    };
}
