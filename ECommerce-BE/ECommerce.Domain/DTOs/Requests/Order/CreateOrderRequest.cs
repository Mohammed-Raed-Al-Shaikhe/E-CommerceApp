namespace ECommerce.Domain.DTOs.Requests.Order;
public class CreateOrderRequest
{
    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryStreet { get; set; } = string.Empty;
    public string DeliveryBuildingNumber { get; set; } = string.Empty;
    public string? CustomerNotes { get; set; }
    public List<OrderItemRequest> Items { get; set; } = [];
}
public class OrderItemRequest { public int ProductId { get; set; } public int Quantity { get; set; } }
