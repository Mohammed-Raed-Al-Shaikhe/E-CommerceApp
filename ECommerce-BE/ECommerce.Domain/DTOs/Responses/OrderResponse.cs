using ECommerce.Domain.Enums;
namespace ECommerce.Domain.DTOs.Responses;
public class OrderResponse
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryStreet { get; set; } = string.Empty;
    public string DeliveryBuildingNumber { get; set; } = string.Empty;
    public DateTime? DeliveryDate { get; set; }
    public string? CustomerNotes { get; set; }
    public int? ReviewRating { get; set; }
    public string? ReviewFeedback { get; set; }
    public List<OrderDetailResponse> Items { get; set; } = [];
}
public class OrderDetailResponse { public int ProductId { get; set; } public string ProductName { get; set; } = string.Empty; public string? ImageUrl { get; set; } public decimal UnitPrice { get; set; } public decimal TaxPercentage { get; set; } public int Quantity { get; set; } public decimal NetPrice { get; set; } }
