using ECommerce.Domain.Enums;
namespace ECommerce.Domain.Entities;
public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryStreet { get; set; } = string.Empty;
    public string DeliveryBuildingNumber { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public string? CustomerNotes { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveryDate { get; set; }
    public ApplicationUser Customer { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = [];
    public Review? Review { get; set; }
}
